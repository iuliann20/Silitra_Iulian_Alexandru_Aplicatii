using MassTransit;

namespace NotificationService.Domain.Events.Payment.IntegrationEvents
{
    [EntityName("payment-succeeded")]
    public sealed record PaymentSucceededIntegrationEvent(Guid OrderId, string PaymentId, decimal Amount, string Currency, DateTime OccurredAtUtc);
}
