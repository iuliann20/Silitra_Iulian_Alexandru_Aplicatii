using MediatR;
using UserService.Application.Abstractions.Messaging;
using UserService.Domain.Repositories;
using UserService.Domain.Shared;

namespace UserService.Application.Commands.Admin.DeactivateUser
{
    public sealed class DeactivateUserCommandHandler : ICommandHandler<DeactivateUserCommand>
    {
        private readonly IUserRepository _users;
        private readonly IUnitOfWork _uow;

        public DeactivateUserCommandHandler(IUserRepository users, IUnitOfWork uow)
        {
            _users = users;
            _uow = uow;
        }

        public async Task<Result> Handle(DeactivateUserCommand request, CancellationToken cancellationToken)
        {
            await _users.SetActiveAsync(request.UserId, false, cancellationToken);
            await _uow.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}
