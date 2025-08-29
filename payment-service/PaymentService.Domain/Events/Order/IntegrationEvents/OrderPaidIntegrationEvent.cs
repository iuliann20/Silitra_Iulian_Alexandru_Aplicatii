using MassTransit;
using PaymentService.Domain.Contracts.Response;

namespace PaymentService.Domain.Events.Order.IntegrationEvents
{
    [EntityName("order-paid")]
    public sealed record OrderPaidIntegrationEvent(Guid OrderId, Guid UserId, IReadOnlyList<OrderItemDto> Items, DateTime OccurredAtUtc);
}
