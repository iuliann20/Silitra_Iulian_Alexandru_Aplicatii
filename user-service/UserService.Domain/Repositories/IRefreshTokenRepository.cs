using UserService.Domain.Entities;

namespace UserService.Domain.Repositories
{
    public interface IRefreshTokenRepository
    {
        Task UpdateTokenAsync(RefreshToken token, CancellationToken ct = default);
        Task<RefreshToken> CreateAsync(RefreshToken refreshToken, CancellationToken ct = default);
        Task<RefreshToken?> GetValidAsync(Guid userId, string token, CancellationToken ct = default);
    }
}
