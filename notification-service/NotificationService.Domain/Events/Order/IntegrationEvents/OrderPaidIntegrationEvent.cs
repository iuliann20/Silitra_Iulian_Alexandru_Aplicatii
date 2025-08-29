using MassTransit;
using NotificationService.Domain.Contracts.Response;

namespace NotificationService.Domain.Events.Order.IntegrationEvents
{
    [EntityName("order-paid")]
    public sealed record OrderPaidIntegrationEvent(Guid OrderId, Guid UserId, IReadOnlyList<OrderItemDto> Items, DateTime OccurredAtUtc);
}
