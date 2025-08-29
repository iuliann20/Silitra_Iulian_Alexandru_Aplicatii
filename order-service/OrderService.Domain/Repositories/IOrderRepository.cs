using OrderService.Domain.Entities;

namespace OrderService.Domain.Repositories
{
    public interface IOrderRepository
    {
        Task<Order?> GetByIdAsync(Guid id, CancellationToken ct = default);
        Task AddAsync(Order order, CancellationToken ct = default);

        Task<(IReadOnlyList<Order> items, int total)> GetForUserAsync(Guid userId, int page, int size, CancellationToken ct = default);
        Task<(IReadOnlyList<Order> items, int total)> SearchAsync(Guid? userId, int? status, DateTime? fromUtc, DateTime? toUtc, int page, int size, CancellationToken ct = default);
    }
}
