using CartService.Domain.Contracts.Response;

namespace CartService.Domain.Events.IntegrationEvents
{
    public sealed record CartUpdatedIntegrationEvent(
    Guid UserId, IReadOnlyList<CartLineDto> Lines, DateTime UpdatedAtUtc
);
}
