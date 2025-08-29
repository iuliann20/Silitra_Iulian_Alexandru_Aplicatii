using PaymentService.Domain.Entities;

namespace PaymentService.Domain.Repositories
{
    public interface IProductSnapshotRepository
    {
        Task<ProductSnapshot?> GetByProductIdAsync(Guid productId, CancellationToken ct = default);
        Task UpsertAsync(ProductSnapshot snapshot, CancellationToken ct = default);
    }
}
