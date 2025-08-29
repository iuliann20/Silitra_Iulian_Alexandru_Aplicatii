namespace CartService.Domain.Events.Product
{
    public sealed record StockAdjustedIntegrationEvent(Guid ProductId, int NewStockQuantity, int Delta, DateTime OccurredAtUtc);
}
