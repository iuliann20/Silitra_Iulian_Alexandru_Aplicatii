using MassTransit;

namespace NotificationService.Domain.Events.Payment.IntegrationEvents
{
    [EntityName("payment-failed")]
    public sealed record PaymentFailedIntegrationEvent(Guid OrderId, string Reason, DateTime OccurredAtUtc);
}
