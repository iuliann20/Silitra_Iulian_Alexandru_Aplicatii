using Microsoft.EntityFrameworkCore;
using UserService.Domain.Entities;
using UserService.Domain.Repositories;

namespace UserService.Persistence.Repositories
{
    public class RefreshTokenRepository : IRefreshTokenRepository
    {
        protected readonly UserServiceDbContext _db;

        public RefreshTokenRepository(UserServiceDbContext db)
        {
            _db = db;
        }

        public async Task<RefreshToken?> GetValidAsync(Guid userId, string token, CancellationToken ct = default)
        {

            var rezult = await _db.Set<RefreshToken>()
               .Where(x => x.UserId == userId && x.Token == token && x.RevokedAtUtc == null && x.ExpiresAtUtc > DateTime.UtcNow)
               .FirstOrDefaultAsync(ct);

            return rezult;
        }

        public async Task<RefreshToken> CreateAsync(RefreshToken refreshToken, CancellationToken ct = default)
        {
            var entity = await _db.Set<RefreshToken>().AddAsync(refreshToken, ct);

            await _db.SaveChangesAsync(ct);

            return entity.Entity;
        }

        public async Task UpdateTokenAsync(RefreshToken token, CancellationToken ct = default)
        {
            _db.Update(token);
            await _db.SaveChangesAsync(ct);
        }
    }
}
