using NotificationService.Domain.Primitives;

namespace NotificationService.Domain.Events.Notification
{
    public sealed record NotificationSentDomainEvent(
    Guid NotificationId,
    Guid? UserId,
    string ToEmail,
    string TemplateKey,
    string? CorrelationId,
    DateTime SentAtUtc
) : IDomainEvent;
}
