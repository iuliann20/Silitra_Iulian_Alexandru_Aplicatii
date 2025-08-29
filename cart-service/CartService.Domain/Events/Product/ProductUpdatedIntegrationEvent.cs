namespace CartService.Domain.Events.Product
{
    public sealed record ProductUpdatedIntegrationEvent(Guid ProductId, string Name, Guid CategoryId, decimal Price, bool IsActive, DateTime OccurredAtUtc);
}
