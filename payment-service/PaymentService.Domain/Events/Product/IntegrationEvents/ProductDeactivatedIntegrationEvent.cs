using MassTransit;

namespace PaymentService.Domain.Events.Product.IntegrationEvents
{
    [EntityName("product-deactivated")]
    public sealed record ProductDeactivatedIntegrationEvent(Guid ProductId, DateTime OccurredAtUtc);
}
