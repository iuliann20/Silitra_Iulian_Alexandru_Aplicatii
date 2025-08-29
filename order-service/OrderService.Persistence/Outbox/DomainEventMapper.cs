using OrderService.Domain.Events.IntegrationEvents;
using OrderService.Domain.Events;
using OrderService.Domain.Primitives;

namespace OrderService.Persistence.Outbox
{
    internal static class DomainEventMapper
    {
        public static IEnumerable<object> Map(IDomainEvent @event)
        {
            var now = DateTime.UtcNow;

            return @event switch
            {
                OrderPlacedDomainEvent e => new object[] {
                new OrderPlacedIntegrationEvent(
                    e.OrderId, e.UserId,
                    e.Items.Select(i => new OrderItemDto(i.ProductId, i.Quantity)).ToList(),
                    now)
            },
                OrderCancelledDomainEvent e => new object[] {
                new OrderCancelledIntegrationEvent(
                    e.OrderId,
                    e.Items.Select(i => new OrderItemDto(i.ProductId, i.Quantity)).ToList(),
                    now)
            },
                OrderPaidDomainEvent e => new object[] {
                new OrderPaidIntegrationEvent(
                    e.OrderId, e.UserId,
                    e.Items.Select(i => new OrderItemDto(i.ProductId, i.Quantity)).ToList(),
                    now)
            },
                _ => Array.Empty<object>()
            };
        }
    }
}
