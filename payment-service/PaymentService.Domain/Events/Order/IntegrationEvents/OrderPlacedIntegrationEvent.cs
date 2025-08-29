using MassTransit;
using PaymentService.Domain.Contracts.Response;

namespace PaymentService.Domain.Events.Order.IntegrationEvents
{
    [EntityName("order-placed")]
    public sealed record OrderPlacedIntegrationEvent(Guid OrderId, Guid UserId, IReadOnlyList<OrderItemDto> Items, DateTime OccurredAtUtc);
}
