using MassTransit;

namespace OrderService.Domain.Events.IntegrationEvents
{
    [EntityName("payment-succeeded")]
    public sealed record PaymentSucceededIntegrationEvent(Guid OrderId, string PaymentId, decimal Amount, string Currency, DateTime OccurredAtUtc);
    [EntityName("payment-failed")]
    public sealed record PaymentFailedIntegrationEvent(Guid OrderId, string Reason, DateTime OccurredAtUtc);

}
