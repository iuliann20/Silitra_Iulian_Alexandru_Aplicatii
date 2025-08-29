using UserService.Domain.Entities;

namespace UserService.Domain.Repositories
{
    public interface IAddressRepository
    {
        Task<IReadOnlyList<Address>> GetByUserAsync(Guid userId, CancellationToken ct = default);
        Task<Address?> GetByIdAsync(Guid addressId, CancellationToken ct = default);
        Task AddAsync(Address address, CancellationToken ct = default);
        void Remove(Address address);

        Task ClearDefaultAsync(Guid userId, CancellationToken ct = default);
    }
}
