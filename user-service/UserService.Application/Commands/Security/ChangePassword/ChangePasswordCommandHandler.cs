using UserService.Application.Abstractions.Messaging;
using UserService.Domain.Repositories;
using UserService.Domain.Services;
using UserService.Domain.Shared;

namespace UserService.Application.Commands.Security.ChangePassword
{
    public sealed class ChangePasswordCommandHandler : ICommandHandler<ChangePasswordCommand>
    {
        private readonly IUserRepository _users;
        private readonly IPasswordHasher _hasher;
        private readonly IUnitOfWork _uow;

        public ChangePasswordCommandHandler(IUserRepository users, IPasswordHasher hasher, IUnitOfWork uow)
        {
            _users = users;
            _hasher = hasher;
            _uow = uow;
        }
        public async Task<Result> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
        {
            var user = await _users.GetByIdAsync(request.UserId, cancellationToken)
                   ?? throw new InvalidOperationException("User not found.");

            if (!_hasher.Verify(request.CurrentPassword, user.PasswordHash))
                throw new UnauthorizedAccessException("Invalid current password.");

            user.PasswordHash = _hasher.Hash(request.NewPassword);
            await _uow.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}
