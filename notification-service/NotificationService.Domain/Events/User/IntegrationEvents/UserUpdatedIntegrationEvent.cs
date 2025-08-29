namespace NotificationService.Domain.Events.User.IntegrationEvents
{
    public sealed record UserUpdatedIntegrationEvent(Guid UserId, string Email, string FullName, DateTime OccurredAtUtc);
}
