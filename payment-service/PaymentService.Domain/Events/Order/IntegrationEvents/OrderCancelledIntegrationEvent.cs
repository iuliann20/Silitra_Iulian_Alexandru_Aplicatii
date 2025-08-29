using MassTransit;
using PaymentService.Domain.Contracts.Response;

namespace PaymentService.Domain.Events.Order.IntegrationEvents
{
    [EntityName("order-cancelled")]
    public sealed record OrderCancelledIntegrationEvent(Guid OrderId, IReadOnlyList<OrderItemDto> Items, DateTime OccurredAtUtc);
}
