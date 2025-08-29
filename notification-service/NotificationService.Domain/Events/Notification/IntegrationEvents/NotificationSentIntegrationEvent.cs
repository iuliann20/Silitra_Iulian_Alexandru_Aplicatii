using MassTransit;

namespace NotificationService.Domain.Events.Notification.IntegrationEvents
{
    public sealed record NotificationSentIntegrationEvent(Guid NotificationId, Guid? UserId, string ToEmail, string TemplateKey, string? CorrelationId, DateTime SentAtUtc);

}
