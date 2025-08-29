using Microsoft.EntityFrameworkCore;
using UserService.Domain.Entities;
using UserService.Domain.Repositories;

namespace UserService.Persistence.Repositories
{
    public class UserRepository : IUserRepository
    {
        protected readonly UserServiceDbContext _db;

        public UserRepository(UserServiceDbContext dbContext)
        {
            _db = dbContext;
        }

        public async Task<bool> ExistsByEmailAsync(string email, CancellationToken ct = default)
        {
            var response = await _db.Set<User>().AnyAsync(x => x.Email == email, ct);

            return response;
        }

        public async Task<Guid> AddAsync(User user, CancellationToken ct = default)
        {
            var entity = await _db.Set<User>().AddAsync(user, ct);

            await _db.SaveChangesAsync(ct);

            return entity.Entity.Id;
        }

        public async Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            var result = await _db.Set<User>().FirstOrDefaultAsync(x => x.Id == id, ct);

            return result;
        }

        public async Task<User?> GetByEmailAsync(string email, CancellationToken ct = default)
        {
            var result = await _db
                   .Set<User>()
                   .FirstOrDefaultAsync(x => x.Email == email, ct);

            return result;
        }

        public async Task<IReadOnlyList<string>> GetRoleNamesAsync(Guid userId, CancellationToken ct = default)
        {
            var result = await _db
                .Set<UserRole>()
                .Include(ur => ur.Role)
                .Where(ur => ur.UserId == userId)
                .Select(ur => ur.Role.Name)
                .ToListAsync(ct);

            return result;
        }

        public async Task AssignRoleAsync(Guid userId, string roleName, CancellationToken ct = default)
        {
            var role = await _db.Set<Role>().FirstOrDefaultAsync(r => r.Name == roleName, ct)
                       ?? throw new InvalidOperationException($"Role '{roleName}' not found.");

            var exists = await _db.Set<UserRole>().AnyAsync(ur => ur.UserId == userId && ur.RoleId == role.Id, ct);
            if (exists) return;

            await _db.Set<UserRole>().AddAsync(new UserRole { UserId = userId, RoleId = role.Id }, ct);
        }

        public async Task RevokeRoleAsync(Guid userId, string roleName, CancellationToken ct = default)
        {
            var role = await _db.Set<Role>().FirstOrDefaultAsync(r => r.Name == roleName, ct)
                       ?? throw new InvalidOperationException($"Role '{roleName}' not found.");

            var link = await _db.Set<UserRole>()
                .FirstOrDefaultAsync(ur => ur.UserId == userId && ur.RoleId == role.Id, ct);

            if (link is null) return;

            _db.Set<UserRole>().Remove(link);
        }

        public async Task<(IReadOnlyList<User> items, int total)> SearchAsync(
        string? email, string? name, bool? isActive,
        DateTime? createdFromUtc, DateTime? createdToUtc,
        string? sortBy, bool sortDesc,
        int pageNumber, int pageSize,
        CancellationToken ct = default)
        {
            var q = _db.Set<User>().AsQueryable();

            if (!string.IsNullOrWhiteSpace(email))
                q = q.Where(u => u.Email.Contains(email));

            if (!string.IsNullOrWhiteSpace(name))
                q = q.Where(u => (u.FirstName ?? "").Contains(name) || (u.LastName ?? "").Contains(name));

            if (isActive.HasValue)
                q = q.Where(u => u.IsActive == isActive.Value);

            if (createdFromUtc.HasValue)
                q = q.Where(u => u.CreatedAt >= createdFromUtc.Value);

            if (createdToUtc.HasValue)
                q = q.Where(u => u.CreatedAt <= createdToUtc.Value);

            (string sb, bool desc) = NormalizeSort(sortBy, sortDesc);
            q = (sb, desc) switch
            {
                ("email", false) => q.OrderBy(u => u.Email),
                ("email", true) => q.OrderByDescending(u => u.Email),
                ("firstname", false) => q.OrderBy(u => u.FirstName),
                ("firstname", true) => q.OrderByDescending(u => u.FirstName),
                ("lastname", false) => q.OrderBy(u => u.LastName),
                ("lastname", true) => q.OrderByDescending(u => u.LastName),
                ("isactive", false) => q.OrderBy(u => u.IsActive).ThenBy(u => u.Email),
                ("isactive", true) => q.OrderByDescending(u => u.IsActive).ThenBy(u => u.Email),
                ("createdat", true) => q.OrderByDescending(u => u.CreatedAt),
                _ => q.OrderBy(u => u.CreatedAt) // default
            };

            pageSize = Math.Clamp(pageSize, 1, 100);
            pageNumber = Math.Max(pageNumber, 1);
            var total = await q.CountAsync(ct);
            var items = await q.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync(ct);

            return (items, total);

            static (string, bool) NormalizeSort(string? sortBy, bool desc)
            {
                var sb = (sortBy ?? "").Trim().ToLowerInvariant();
                return (sb, desc);
            }
        }

        public async Task SetActiveAsync(Guid userId, bool isActive, CancellationToken ct = default)
        {
            var user = await _db.Set<User>().FirstOrDefaultAsync(u => u.Id == userId, ct)
                       ?? throw new InvalidOperationException("User not found.");

            user.IsActive = isActive;
        }
    }
}
