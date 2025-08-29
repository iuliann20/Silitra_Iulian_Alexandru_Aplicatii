using UserService.Domain.Events.User;
using UserService.Domain.Events.User.IntegrationEvents;
using UserService.Domain.Primitives;

namespace UserService.Persistence.Outbox
{
    internal static class DomainEventMapper
    {
        public static IEnumerable<object> Map(IDomainEvent @event)
        {
            var now = DateTime.UtcNow;

            return @event switch
            {
                UserRegisteredDomainEvent e => new object[]
                {
                    new UserRegisteredIntegrationEvent(e.UserId, e.Email,e.FullName, e.OccurredAtUtc)
                },
                _ => Array.Empty<object>()
            };
        }
    }
}
