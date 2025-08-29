using MassTransit;

namespace PaymentService.Domain.Events.Product.IntegrationEvents
{
    [EntityName("product-updated")]
    public sealed record ProductUpdatedIntegrationEvent(Guid ProductId, string Name, Guid CategoryId, decimal Price, bool IsActive, DateTime OccurredAtUtc);
}
