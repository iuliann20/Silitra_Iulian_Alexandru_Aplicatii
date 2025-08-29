using CartService.Domain.Entities;
using CartService.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace CartService.Persistence.Repositories
{
    public sealed class ProductSnapshotRepository : IProductSnapshotRepository
    {
        private readonly CartServiceDbContext _db;
        public ProductSnapshotRepository(CartServiceDbContext db) => _db = db;

        public Task<ProductSnapshot?> GetByProductIdAsync(Guid productId, CancellationToken ct = default) =>
            _db.Set<ProductSnapshot>().FirstOrDefaultAsync(p => p.ProductId == productId, ct);

        public async Task UpsertAsync(ProductSnapshot s, CancellationToken ct = default)
        {
            var existing = await _db.Set<ProductSnapshot>().FirstOrDefaultAsync(p => p.ProductId == s.ProductId, ct);
            if (existing is null)
            {
                await _db.Set<ProductSnapshot>().AddAsync(s, ct);
            }
            else
            {
                existing.Name = s.Name;
                existing.CategoryId = s.CategoryId;
                existing.Price = s.Price;
                existing.IsActive = s.IsActive;
                existing.StockQuantity = s.StockQuantity;
                existing.LastUpdatedUtc = DateTime.UtcNow;
            }
        }
    }
}
