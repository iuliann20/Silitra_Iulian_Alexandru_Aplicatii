using NotificationService.Domain.Entities;

namespace NotificationService.Domain.Repositories
{
    public interface IUserProfileRepository
    {
        Task<UserProfile?> GetByUserIdAsync(Guid userId, CancellationToken ct = default);
        Task UpsertAsync(UserProfile profile, CancellationToken ct = default);
    }
}
