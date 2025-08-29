using CartService.Domain.Events.Order;

namespace CartService.Domain.Events.Order
{
    public sealed record OrderPaidIntegrationEvent(Guid OrderId, Guid UserId, IReadOnlyList<OrderItemDto> Items, DateTime OccurredAtUtc);
}
