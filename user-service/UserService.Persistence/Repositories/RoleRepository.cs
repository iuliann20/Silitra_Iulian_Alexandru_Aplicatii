using Microsoft.EntityFrameworkCore;
using UserService.Domain.Entities;
using UserService.Domain.Repositories;

namespace UserService.Persistence.Repositories
{
    public class RoleRepository : IRoleRepository
    {
        protected readonly UserServiceDbContext _db;

        public RoleRepository(UserServiceDbContext db)
        {
            _db = db;
        }

        public async Task<Guid> GetGuidDefaultUser()
        {
            var result = await _db.Set<Role>()
                .FirstOrDefaultAsync(x => x.Name == "User");

            if (result == null)
            {
                throw new InvalidOperationException("Default user role not found.");
            }

            return result.Id;
        }

        public async Task AddUserRole(UserRole userRole, CancellationToken cancellationToken)
        {
            await _db.Set<UserRole>().AddAsync(userRole, cancellationToken);
        }
    }
}
