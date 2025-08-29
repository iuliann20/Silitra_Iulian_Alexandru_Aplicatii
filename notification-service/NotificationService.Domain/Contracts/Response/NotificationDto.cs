using NotificationService.Domain.Enums;

namespace NotificationService.Domain.Contracts.Response
{
    public sealed class NotificationDto
    {
        public Guid Id { get; init; }
        public Guid? UserId { get; init; }
        public string ToEmail { get; init; } = default!;
        public string TemplateKey { get; init; } = default!;
        public NotificationStatus Status { get; init; }
        public int Attempts { get; init; }
        public string? LastError { get; init; }
        public DateTime CreatedAtUtc { get; init; }
        public DateTime? SentAtUtc { get; init; }
    }
}
