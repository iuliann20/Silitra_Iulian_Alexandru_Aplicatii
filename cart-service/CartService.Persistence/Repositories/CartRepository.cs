using CartService.Domain.Entities;
using CartService.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace CartService.Persistence.Repositories
{
    public sealed class CartRepository : ICartRepository
    {
        private readonly CartServiceDbContext _db;
        public CartRepository(CartServiceDbContext db) => _db = db;

        public Task<Cart?> GetByUserIdAsync(Guid userId, CancellationToken ct = default) =>
        _db.Set<Cart>().Include(x=> x.Items).FirstOrDefaultAsync(c => c.UserId == userId, ct);

        public Task<Cart?> GetByGuestKeyAsync(string guestKey, CancellationToken ct = default) =>
            _db.Set<Cart>().Include(x => x.Items).FirstOrDefaultAsync(c => c.GuestKey == guestKey, ct);

        public async Task AddAsync(Cart cart, CancellationToken ct = default) =>
            await _db.Set<Cart>().AddAsync(cart, ct);

        public Task RemoveAsync(Cart cart, CancellationToken ct = default)
        {
            _db.Set<Cart>().Remove(cart);
            return Task.CompletedTask;
        }
    }
}
