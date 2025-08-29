using Microsoft.AspNetCore.Identity;
using UserService.Domain.Entities;

namespace UserService.Infrastructure.Services
{
    public sealed class PasswordHasher : Domain.Services.IPasswordHasher
    {
        private readonly PasswordHasher<User> _hasher = new();

        public string Hash(string plain) => _hasher.HashPassword(default!, plain);

        public bool Verify(string plain, string hash)
            => _hasher.VerifyHashedPassword(default!, hash, plain) is PasswordVerificationResult.Success or PasswordVerificationResult.SuccessRehashNeeded;
    }

}
