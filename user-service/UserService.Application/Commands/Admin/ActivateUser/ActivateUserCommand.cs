using MediatR;
using UserService.Application.Abstractions.Messaging;

namespace UserService.Application.Commands.Admin.ActivateUser
{
    public sealed record ActivateUserCommand(Guid UserId) : ICommand;
}
