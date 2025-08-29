using Microsoft.EntityFrameworkCore;
using OrderService.Domain.Entities;
using OrderService.Domain.Repositories;

namespace OrderService.Persistence.Repositories
{
    public sealed class OrderRepository : IOrderRepository
    {
        private readonly OrderServiceDbContext _db;
        public OrderRepository(OrderServiceDbContext db) => _db = db;

        public Task<Order?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
            _db.Set<Order>().Include(o => o.Items).FirstOrDefaultAsync(o => o.Id == id, ct);

        public async Task AddAsync(Order order, CancellationToken ct = default) =>
            await _db.Set<Order>().AddAsync(order, ct);

        public async Task<(IReadOnlyList<Order> items, int total)> GetForUserAsync(Guid userId, int page, int size, CancellationToken ct = default)
        {
            var q = _db.Set<Order>().Include(o => o.Items).Where(o => o.UserId == userId).OrderByDescending(o => o.CreatedAtUtc);
            var total = await q.CountAsync(ct);
            var items = await q.Skip((Math.Max(page, 1) - 1) * Math.Clamp(size, 1, 100)).Take(Math.Clamp(size, 1, 100)).ToListAsync(ct);
            return (items, total);
        }

        public async Task<(IReadOnlyList<Order> items, int total)> SearchAsync(Guid? userId, int? status, DateTime? fromUtc, DateTime? toUtc, int page, int size, CancellationToken ct = default)
        {
            var q = _db.Set<Order>().Include(o => o.Items).AsQueryable();
            if (userId.HasValue) q = q.Where(o => o.UserId == userId.Value);
            if (status.HasValue) q = q.Where(o => (int)o.Status == status.Value);
            if (fromUtc.HasValue) q = q.Where(o => o.CreatedAtUtc >= fromUtc.Value);
            if (toUtc.HasValue) q = q.Where(o => o.CreatedAtUtc <= toUtc.Value);

            q = q.OrderByDescending(o => o.CreatedAtUtc);
            var total = await q.CountAsync(ct);
            var items = await q.Skip((Math.Max(page, 1) - 1) * Math.Clamp(size, 1, 100)).Take(Math.Clamp(size, 1, 100)).ToListAsync(ct);
            return (items, total);
        }
    }
}
