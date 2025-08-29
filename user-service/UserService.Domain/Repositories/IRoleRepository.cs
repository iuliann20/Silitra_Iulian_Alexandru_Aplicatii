using UserService.Domain.Entities;

namespace UserService.Domain.Repositories
{
    public interface IRoleRepository
    {
        Task<Guid> GetGuidDefaultUser();
        Task AddUserRole(UserRole userRole, CancellationToken cancellationToken);
    }
}
