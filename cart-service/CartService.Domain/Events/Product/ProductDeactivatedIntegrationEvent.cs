namespace CartService.Domain.Events.Product
{
    public sealed record ProductDeactivatedIntegrationEvent(Guid ProductId, DateTime OccurredAtUtc);
}
