using MediatR;
using UserService.Application.Abstractions.Messaging;

namespace UserService.Application.Commands.Auth.Refresh
{
    public sealed record RefreshTokenCommand(Guid UserId, string RefreshToken)
    : ICommand<(string accessToken, DateTime accessExpiresAt, string refreshToken, DateTime refreshExpiresAt)>;
}
