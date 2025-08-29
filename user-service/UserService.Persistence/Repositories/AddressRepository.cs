using Microsoft.EntityFrameworkCore;
using UserService.Domain.Entities;
using UserService.Domain.Repositories;

namespace UserService.Persistence.Repositories
{
    public sealed class AddressRepository : IAddressRepository
    {
        private readonly UserServiceDbContext _db;
        public AddressRepository(UserServiceDbContext db) => _db = db;

        public Task<IReadOnlyList<Address>> GetByUserAsync(Guid userId, CancellationToken ct = default)
            => _db.Set<Address>()
                  .Where(a => a.UserId == userId)
                  .OrderByDescending(a => a.IsDefault)
                  .ThenBy(a => a.City)
                  .ToListAsync(ct)
                  .ContinueWith(t => (IReadOnlyList<Address>)t.Result, ct);

        public Task<Address?> GetByIdAsync(Guid addressId, CancellationToken ct = default)
            => _db.Set<Address>().FirstOrDefaultAsync(a => a.Id == addressId, ct);

        public async Task AddAsync(Address address, CancellationToken ct = default)
            => await _db.Set<Address>().AddAsync(address, ct);

        public void Remove(Address address) => _db.Set<Address>().Remove(address);

        public async Task ClearDefaultAsync(Guid userId, CancellationToken ct = default)
            => await _db.Set<Address>()
                        .Where(a => a.UserId == userId && a.IsDefault)
                        .ExecuteUpdateAsync(s => s.SetProperty(a => a.IsDefault, false), ct);
    }
}
