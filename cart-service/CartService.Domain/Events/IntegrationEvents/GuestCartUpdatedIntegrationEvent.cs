using CartService.Domain.Contracts.Response;
using MassTransit;

namespace CartService.Domain.Events.IntegrationEvents
{
    [EntityName("guest-cart-updated")]
    public sealed record GuestCartUpdatedIntegrationEvent(
     string GuestKey, IReadOnlyList<CartLineDto> Lines, DateTime UpdatedAtUtc
 );
}
