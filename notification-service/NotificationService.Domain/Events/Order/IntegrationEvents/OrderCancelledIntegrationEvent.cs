using MassTransit;
using NotificationService.Domain.Contracts.Response;

namespace NotificationService.Domain.Events.Order.IntegrationEvents
{
    [EntityName("order-cancelled")]
    public sealed record OrderCancelledIntegrationEvent(Guid OrderId, IReadOnlyList<OrderItemDto> Items, DateTime OccurredAtUtc);
}
