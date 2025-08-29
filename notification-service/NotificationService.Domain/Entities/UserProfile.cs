using NotificationService.Domain.Primitives;

namespace NotificationService.Domain.Entities
{
    public sealed class UserProfile : Entity
    {
        public UserProfile() : base(Guid.NewGuid()) { }

        public Guid UserId { get; set; }
        public string Email { get; set; } = default!;
        public string FullName { get; set; } = default!;
        public bool IsActive { get; set; }
        public DateTime LastUpdatedUtc { get; set; } = DateTime.UtcNow;
    }
}
