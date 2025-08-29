using OrderService.Domain.Contracts.Response;
using OrderService.Domain.Primitives;

namespace OrderService.Domain.Events
{
    public sealed record OrderCancelledDomainEvent(Guid OrderId, IReadOnlyList<OrderItemSnapshot> Items, string Reason) : IDomainEvent;
}
