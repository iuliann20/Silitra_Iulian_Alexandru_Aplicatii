using UserService.Domain.Entities;

namespace UserService.Application.Abstractions.Authentication
{
    public interface IRefreshTokenService
    {
        Task<RefreshToken> CreateAsync(Guid userId, CancellationToken ct = default);
        Task<RefreshToken?> GetValidAsync(Guid userId, string token, CancellationToken ct = default);
        Task RevokeAsync(RefreshToken token, CancellationToken ct = default);
    }
}
