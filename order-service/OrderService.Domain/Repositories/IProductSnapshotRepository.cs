using OrderService.Domain.Entities;

namespace OrderService.Domain.Repositories
{
    public interface IProductSnapshotRepository
    {
        Task<ProductSnapshot?> GetByProductIdAsync(Guid productId, CancellationToken ct = default);
        Task UpsertAsync(ProductSnapshot snapshot, CancellationToken ct = default);
    }
}
