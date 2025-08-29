namespace NotificationService.Domain.Events.User.IntegrationEvents
{
    public sealed record UserDeactivatedIntegrationEvent(Guid UserId, DateTime OccurredAtUtc);
}
