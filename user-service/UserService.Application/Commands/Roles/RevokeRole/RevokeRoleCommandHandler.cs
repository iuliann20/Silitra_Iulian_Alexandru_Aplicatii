using UserService.Application.Abstractions.Messaging;
using UserService.Domain.Repositories;
using UserService.Domain.Shared;

namespace UserService.Application.Commands.Roles.RevokeRole
{
    public sealed class RevokeRoleCommandHandler : ICommandHandler<RevokeRoleCommand>
    {
        private readonly IUserRepository _users;
        private readonly IUnitOfWork _uow;

        public RevokeRoleCommandHandler(IUserRepository users, IUnitOfWork uow)
        {
            _users = users;
            _uow = uow;
        }

        public async Task<Result> Handle(RevokeRoleCommand request, CancellationToken cancellationToken)
        {
            var user = await _users.GetByIdAsync(request.UserId, cancellationToken)
                   ?? throw new InvalidOperationException("User not found.");

            await _users.RevokeRoleAsync(user.Id, request.RoleName, cancellationToken);
            await _uow.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}
