using Microsoft.EntityFrameworkCore;
using PaymentService.Domain.Entities;
using PaymentService.Domain.Repositories;

namespace PaymentService.Persistence.Repositories
{
    public sealed class ProductSnapshotRepository : IProductSnapshotRepository
    {
        private readonly PaymentServiceDbContext _dbContext;
        public ProductSnapshotRepository(PaymentServiceDbContext db) => _dbContext = db;

        public async Task<ProductSnapshot?> GetByProductIdAsync(Guid productId, CancellationToken ct = default)
        {
            var snapshot = await _dbContext.Set<ProductSnapshot>().FirstOrDefaultAsync(p => p.ProductId == productId, ct);

            return snapshot;
        }

        public async Task UpsertAsync(ProductSnapshot snapshot, CancellationToken ct = default)
        {
            var existing = await _dbContext.Set<ProductSnapshot>().FirstOrDefaultAsync(p => p.ProductId == snapshot.ProductId, ct);

            if (existing is null)
            {
                await _dbContext.Set<ProductSnapshot>().AddAsync(snapshot, ct);
            }
            else
            {
                existing.Name = snapshot.Name;
                existing.Price = snapshot.Price;
                existing.IsActive = snapshot.IsActive;
                existing.StockQuantity = snapshot.StockQuantity;
                existing.LastUpdatedUtc = DateTime.UtcNow;
            }
        }
    }
}
