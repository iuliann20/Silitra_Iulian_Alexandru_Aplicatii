using MassTransit;

namespace CartService.Domain.Events.Order
{
    [EntityName("order-placed")]
    public sealed record OrderPlacedIntegrationEvent(Guid OrderId, Guid UserId, IReadOnlyList<OrderItemDto> Items, DateTime OccurredAtUtc);
}
