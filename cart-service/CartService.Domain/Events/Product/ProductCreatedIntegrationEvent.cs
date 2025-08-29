namespace CartService.Domain.Events.Product
{
    public sealed record ProductCreatedIntegrationEvent(Guid ProductId, string Name, Guid CategoryId, decimal Price, int StockQuantity, bool IsActive, DateTime OccurredAtUtc);
}
