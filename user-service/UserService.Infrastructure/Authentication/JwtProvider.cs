using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using UserService.Application.Abstractions.Authentication;
using UserService.Domain.Entities;

namespace UserService.Infrastructure.Authentication
{
    public sealed class JwtProvider : IJwtProvider
    {
        private readonly IConfiguration _cfg;
        public JwtProvider(IConfiguration cfg) => _cfg = cfg;

        public (string accessToken, DateTime expiresAtUtc) CreateAccessToken(User user, IEnumerable<string> roles)
        {
            var issuer = _cfg["Jwt:Issuer"]!;
            var audience = _cfg["Jwt:Audience"]!;
            var signingKey = _cfg["Jwt:SigningKey"]!;
            var minutes = int.Parse(_cfg["Jwt:AccessTokenMinutes"] ?? "30");

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var now = DateTime.UtcNow;
            var expires = now.AddMinutes(minutes);

            var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

            claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                notBefore: now,
                expires: expires,
                signingCredentials: creds);

            var accessToken = new JwtSecurityTokenHandler().WriteToken(token);
            return (accessToken, expires);
        }
    }
}
