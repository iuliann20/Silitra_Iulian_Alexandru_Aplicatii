using MassTransit;

namespace PaymentService.Domain.Events.Product.IntegrationEvents
{
    [EntityName("stock-adjusted")]
    public sealed record StockAdjustedIntegrationEvent(Guid ProductId, int NewStockQuantity, int Delta, DateTime OccurredAtUtc);
}
