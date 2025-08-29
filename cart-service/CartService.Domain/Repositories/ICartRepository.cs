using CartService.Domain.Entities;

namespace CartService.Domain.Repositories
{
    public interface ICartRepository
    {
        Task<Cart?> GetByUserIdAsync(Guid userId, CancellationToken ct = default);
        Task<Cart?> GetByGuestKeyAsync(string guestKey, CancellationToken ct = default);
        Task AddAsync(Cart cart, CancellationToken ct = default);
        Task RemoveAsync(Cart cart, CancellationToken ct = default);
    }
}
