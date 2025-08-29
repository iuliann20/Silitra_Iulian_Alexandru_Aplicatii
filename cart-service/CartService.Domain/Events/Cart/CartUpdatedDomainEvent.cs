using CartService.Domain.Contracts.Response;
using CartService.Domain.Primitives;

namespace CartService.Domain.Events.Cart
{
    public sealed record CartUpdatedDomainEvent(
    Guid UserId, string? GuestKey, IReadOnlyList<CartLineSnapshot> Lines, DateTime UpdatedAtUtc
) : IDomainEvent;
}
