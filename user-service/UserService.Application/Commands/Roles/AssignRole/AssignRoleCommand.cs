using UserService.Application.Abstractions.Messaging;

namespace UserService.Application.Commands.Roles.AssignRole
{
    public sealed record AssignRoleCommand(Guid UserId, string RoleName) : ICommand;
}
