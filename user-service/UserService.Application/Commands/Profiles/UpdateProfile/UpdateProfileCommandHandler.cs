using UserService.Application.Abstractions.Messaging;
using UserService.Domain.Repositories;
using UserService.Domain.Shared;

namespace UserService.Application.Commands.Profiles.UpdateProfile
{
    public sealed class UpdateProfileCommandHandler : ICommandHandler<UpdateProfileCommand>
    {
        private readonly IUserRepository _users;
        private readonly IUnitOfWork _uow;

        public UpdateProfileCommandHandler(IUserRepository users, IUnitOfWork uow)
        {
            _users = users; _uow = uow;
        }

        public async Task<Result> Handle(UpdateProfileCommand request, CancellationToken cancellationToken)
        {
            var user = await _users.GetByIdAsync(request.UserId, cancellationToken)
                   ?? throw new InvalidOperationException("User not found.");

            user.FirstName = request.FirstName;
            user.LastName = request.LastName;
            user.PhoneNumber = request.Phone;

            await _uow.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}
