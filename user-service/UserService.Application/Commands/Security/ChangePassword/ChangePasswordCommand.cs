using UserService.Application.Abstractions.Messaging;

namespace UserService.Application.Commands.Security.ChangePassword
{
    public sealed record ChangePasswordCommand(Guid UserId, string CurrentPassword, string NewPassword) : ICommand;
}
