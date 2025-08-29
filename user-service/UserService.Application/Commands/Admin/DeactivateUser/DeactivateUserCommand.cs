using UserService.Application.Abstractions.Messaging;

namespace UserService.Application.Commands.Admin.DeactivateUser
{
    public sealed record DeactivateUserCommand(Guid UserId) : ICommand;
}
