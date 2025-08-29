using UserService.Domain.Entities;

namespace UserService.Domain.Repositories
{
    public interface IUserRepository
    {
        Task<bool> ExistsByEmailAsync(string email, CancellationToken ct = default);
        Task<Guid> AddAsync(User user, CancellationToken ct = default);
        Task<User?> GetByEmailAsync(string email, CancellationToken ct = default);
        Task<IReadOnlyList<string>> GetRoleNamesAsync(Guid userId, CancellationToken ct = default);
        Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default);
        Task AssignRoleAsync(Guid userId, string roleName, CancellationToken ct = default);
        Task RevokeRoleAsync(Guid userId, string roleName, CancellationToken ct = default);
        Task<(IReadOnlyList<User> items, int total)> SearchAsync(
        string? email, string? name, bool? isActive,
        DateTime? createdFromUtc, DateTime? createdToUtc,
        string? sortBy, bool sortDesc,
        int pageNumber, int pageSize,
        CancellationToken ct = default);
        Task SetActiveAsync(Guid userId, bool isActive, CancellationToken ct = default);
    }
}
