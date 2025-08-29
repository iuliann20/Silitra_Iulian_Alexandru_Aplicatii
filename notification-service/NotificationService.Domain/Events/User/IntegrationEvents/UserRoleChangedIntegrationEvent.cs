namespace NotificationService.Domain.Events.User.IntegrationEvents
{
    public sealed record UserRoleChangedIntegrationEvent(Guid UserId, string[] Roles, DateTime OccurredAtUtc);
}
