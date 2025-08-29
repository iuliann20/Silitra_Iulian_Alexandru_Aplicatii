using NotificationService.Domain.Events.Notification;
using NotificationService.Domain.Events.Notification.IntegrationEvents;
using NotificationService.Domain.Primitives;

namespace NotificationService.Persistence.Outbox
{
    internal static class DomainEventMapper
    {
        public static IEnumerable<object> Map(IDomainEvent @event)
        {
            return @event switch
            {
                NotificationSentDomainEvent e => new object[] {
                new NotificationSentIntegrationEvent(e.NotificationId, e.UserId, e.ToEmail, e.TemplateKey, e.CorrelationId, e.SentAtUtc)
            },
                _ => Array.Empty<object>()
            };
        }
    }
}
