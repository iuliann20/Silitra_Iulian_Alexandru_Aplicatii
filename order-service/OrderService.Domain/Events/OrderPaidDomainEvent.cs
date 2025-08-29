using OrderService.Domain.Contracts.Response;
using OrderService.Domain.Primitives;

namespace OrderService.Domain.Events
{
    public sealed record OrderPaidDomainEvent(Guid OrderId, Guid UserId, IReadOnlyList<OrderItemSnapshot> Items) : IDomainEvent;
}
