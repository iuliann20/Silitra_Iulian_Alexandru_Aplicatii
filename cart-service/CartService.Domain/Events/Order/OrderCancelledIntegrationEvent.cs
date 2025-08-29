using CartService.Domain.Events.Order;

namespace CartService.Domain.Events.Order
{
    public sealed record OrderCancelledIntegrationEvent(Guid OrderId, IReadOnlyList<OrderItemDto> Items, DateTime OccurredAtUtc);
}
