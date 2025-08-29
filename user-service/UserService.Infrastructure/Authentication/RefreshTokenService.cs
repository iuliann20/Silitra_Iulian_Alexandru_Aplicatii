using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using UserService.Application.Abstractions.Authentication;
using UserService.Domain.Entities;
using UserService.Domain.Repositories;
using UserService.Persistence;

namespace UserService.Infrastructure.Authentication
{
    public sealed class RefreshTokenService : IRefreshTokenService
    {
        private readonly UserServiceDbContext _db;
        private readonly IConfiguration _cfg;
        private readonly IRefreshTokenRepository _refreshTokenRepository;
        public RefreshTokenService(UserServiceDbContext db, IConfiguration cfg, IRefreshTokenRepository refreshTokenRepository)
        {
            _db = db;
            _cfg = cfg;
            _refreshTokenRepository = refreshTokenRepository;
        }

        public async Task<RefreshToken> CreateAsync(Guid userId, CancellationToken ct = default)
        {
            var days = int.Parse(_cfg["Jwt:RefreshTokenDays"] ?? "7");
            var token = new RefreshToken
            {
                UserId = userId,
                Token = Convert.ToBase64String(Guid.NewGuid().ToByteArray()) + Convert.ToBase64String(Guid.NewGuid().ToByteArray()),
                CreatedAtUtc = DateTime.UtcNow,
                ExpiresAtUtc = DateTime.UtcNow.AddDays(days)
            };

            token = await _refreshTokenRepository.CreateAsync(token, ct);

            return token;
        }

        public async Task<RefreshToken?> GetValidAsync(Guid userId, string token, CancellationToken ct = default)
        {
            var rezult = await _refreshTokenRepository.GetValidAsync(userId, token, ct);

            return rezult;
        }

        public async Task RevokeAsync(RefreshToken token, CancellationToken ct = default)
        {
            token.RevokedAtUtc = DateTime.UtcNow;
            _db.Update(token);
            await _refreshTokenRepository.UpdateTokenAsync(token, ct);
        }
    }
}
