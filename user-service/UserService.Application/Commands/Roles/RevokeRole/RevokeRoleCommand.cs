using UserService.Application.Abstractions.Messaging;

namespace UserService.Application.Commands.Roles.RevokeRole
{
    public sealed record RevokeRoleCommand(Guid UserId, string RoleName) : ICommand;
}
