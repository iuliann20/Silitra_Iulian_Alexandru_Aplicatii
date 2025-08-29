using UserService.Application.Abstractions.Authentication;
using UserService.Application.Abstractions.Messaging;
using UserService.Domain.Repositories;
using UserService.Domain.Services;
using UserService.Domain.Shared;

namespace UserService.Application.Commands.Auth.Login
{
    public sealed class LoginCommandHandler : ICommandHandler<LoginCommand, (string, DateTime, string, DateTime)>
    {
        private readonly IUserRepository _users;
        private readonly IPasswordHasher _hasher;
        private readonly IJwtProvider _jwt;
        private readonly IRefreshTokenService _refresh;

        public LoginCommandHandler(IUserRepository users, IPasswordHasher hasher, IJwtProvider jwt, IRefreshTokenService refresh)
        {
            _users = users;
            _hasher = hasher;
            _jwt = jwt;
            _refresh = refresh;
        }

        public async Task<Result<(string, DateTime, string, DateTime)>> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var user = await _users.GetByEmailAsync(request.Email, cancellationToken);
            if (user is null) throw new UnauthorizedAccessException("Invalid credentials.");

            if (!_hasher.Verify(request.Password, user.PasswordHash))
                throw new UnauthorizedAccessException("Invalid credentials.");

            var roles = await _users.GetRoleNamesAsync(user.Id, cancellationToken);
            var (access, exp) = _jwt.CreateAccessToken(user, roles);

            var refresh = await _refresh.CreateAsync(user.Id, cancellationToken);

            return (access, exp, refresh.Token, refresh.ExpiresAtUtc);
        }
    }
}
