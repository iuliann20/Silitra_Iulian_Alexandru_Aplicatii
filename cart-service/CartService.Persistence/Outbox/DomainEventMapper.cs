using CartService.Domain.Contracts.Response;
using CartService.Domain.Events.Cart;
using CartService.Domain.Events.IntegrationEvents;
using CartService.Domain.Primitives;

namespace CartService.Persistence.Outbox
{
    internal static class DomainEventMapper
    {
        public static IEnumerable<object> Map(IDomainEvent @event)
        {
            return @event switch
            {
                CartUpdatedDomainEvent e when e.UserId != Guid.Empty => new object[]
                {
                new CartUpdatedIntegrationEvent(
                    e.UserId,
                    e.Lines.Select(l => new CartLineDto(l.ProductId, l.Quantity)).ToList(),
                    e.UpdatedAtUtc)
                },

                CartUpdatedDomainEvent e when string.IsNullOrWhiteSpace(e.GuestKey) == false => new object[]
                {
                new GuestCartUpdatedIntegrationEvent(
                    e.GuestKey!,
                    e.Lines.Select(l => new CartLineDto(l.ProductId, l.Quantity)).ToList(),
                    e.UpdatedAtUtc)
                },

                _ => Array.Empty<object>()
            };
        }
    }
}
