using UserService.Application.Abstractions.Authentication;
using UserService.Application.Abstractions.Messaging;
using UserService.Domain.Repositories;
using UserService.Domain.Shared;

namespace UserService.Application.Commands.Auth.Refresh
{
    public sealed class RefreshTokenCommandHandler : ICommandHandler<RefreshTokenCommand, (string, DateTime, string, DateTime)>
    {
        private readonly IUserRepository _users;
        private readonly IJwtProvider _jwt;
        private readonly IRefreshTokenService _refresh;

        public RefreshTokenCommandHandler(IUserRepository users, IJwtProvider jwt, IRefreshTokenService refresh)
        {
            _users = users;
            _jwt = jwt;
            _refresh = refresh;
        }
        public async Task<Result<(string, DateTime, string, DateTime)>> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
        {
            var user = await _users.GetByIdAsync(request.UserId, cancellationToken) ?? throw new UnauthorizedAccessException();

            var existing = await _refresh.GetValidAsync(request.UserId, request.RefreshToken, cancellationToken);
            if (existing is null) throw new UnauthorizedAccessException();

            await _refresh.RevokeAsync(existing, cancellationToken);
            var newRt = await _refresh.CreateAsync(user.Id, cancellationToken);

            var roles = await _users.GetRoleNamesAsync(user.Id, cancellationToken);
            var (access, exp) = _jwt.CreateAccessToken(user, roles);

            return (access, exp, newRt.Token, newRt.ExpiresAtUtc);
        }
    }
}
