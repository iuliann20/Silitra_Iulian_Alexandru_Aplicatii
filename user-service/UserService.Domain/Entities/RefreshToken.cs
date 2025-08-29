using UserService.Domain.Primitives;

namespace UserService.Domain.Entities
{
    public class RefreshToken : Entity
    {
        public RefreshToken() : base(Guid.NewGuid()) { }

        public Guid UserId { get; set; }
        public string Token { get; set; } = default!;
        public DateTime ExpiresAtUtc { get; set; }
        public DateTime CreatedAtUtc { get; set; }
        public DateTime? RevokedAtUtc { get; set; }

        public bool IsActive => RevokedAtUtc is null && DateTime.UtcNow < ExpiresAtUtc;
    }
}
