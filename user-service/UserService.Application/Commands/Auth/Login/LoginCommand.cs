using MediatR;
using UserService.Application.Abstractions.Messaging;

namespace UserService.Application.Commands.Auth.Login
{
    public sealed record LoginCommand(string Email, string Password) : ICommand<(string accessToken, DateTime accessExpiresAt, string refreshToken, DateTime refreshExpiresAt)>;
}
