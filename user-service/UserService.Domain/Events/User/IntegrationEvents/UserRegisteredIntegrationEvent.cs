using MassTransit;

namespace UserService.Domain.Events.User.IntegrationEvents
{
    [EntityName("user-registered")]
    public sealed record UserRegisteredIntegrationEvent(
    Guid UserId,
    string Email,
    string FullName,
    DateTime OccurredAtUtc
);
}
