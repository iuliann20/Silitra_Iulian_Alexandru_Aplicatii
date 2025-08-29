using UserService.Domain.Entities;

namespace UserService.Application.Abstractions.Authentication
{
    public interface IJwtProvider
    {
        (string accessToken, DateTime expiresAtUtc) CreateAccessToken(User user, IEnumerable<string> roles);
    }
}
