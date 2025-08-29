using Microsoft.EntityFrameworkCore;
using NotificationService.Domain.Entities;
using NotificationService.Domain.Repositories;

namespace NotificationService.Persistence.Repositories
{
    public sealed class UserProfileRepository : IUserProfileRepository
    {
        private readonly NotificationServiceDbContext _db;
        public UserProfileRepository(NotificationServiceDbContext db) => _db = db;

        public Task<UserProfile?> GetByUserIdAsync(Guid userId, CancellationToken ct = default) =>
            _db.Set<UserProfile>().FirstOrDefaultAsync(u => u.UserId == userId, ct);

        public async Task UpsertAsync(UserProfile profile, CancellationToken ct = default)
        {
            var existing = await _db.Set<UserProfile>().FirstOrDefaultAsync(u => u.UserId == profile.UserId, ct);
            if (existing is null)
            {
                await _db.Set<UserProfile>().AddAsync(profile, ct);
            }
            else
            {
                existing.Email = profile.Email;
                existing.FullName = profile.FullName;
                existing.IsActive = profile.IsActive;
                existing.LastUpdatedUtc = DateTime.UtcNow;
            }
        }
    }
}
