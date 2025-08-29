using MassTransit;

namespace PaymentService.Domain.Events.Product.IntegrationEvents
{
    [EntityName("product-created")]
    public sealed record ProductCreatedIntegrationEvent(Guid ProductId, string Name, Guid CategoryId, decimal Price, int StockQuantity, bool IsActive, DateTime OccurredAtUtc);
}
