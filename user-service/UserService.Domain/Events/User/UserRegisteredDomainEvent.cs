using UserService.Domain.Primitives;

namespace UserService.Domain.Events.User
{
    public sealed record UserRegisteredDomainEvent(
    Guid UserId,
    string Email,
    string FullName,
    DateTime OccurredAtUtc
) : IDomainEvent;
}
