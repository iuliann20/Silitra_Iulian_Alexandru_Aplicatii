using MassTransit;
using NotificationService.Domain.Contracts.Response;

namespace NotificationService.Domain.Events.Order.IntegrationEvents
{
    [EntityName("order-placed")]
    public sealed record OrderPlacedIntegrationEvent(Guid OrderId, Guid UserId, IReadOnlyList<OrderItemDto> Items, DateTime OccurredAtUtc);
}
