using MassTransit;
using UserService.Application.Abstractions.Messaging;
using UserService.Domain.Entities;
using UserService.Domain.Events.User.IntegrationEvents;
using UserService.Domain.Repositories;
using UserService.Domain.Services;
using UserService.Domain.Shared;

namespace UserService.Application.Commands.Users.CreateUser
{
    internal sealed class CreateUserCommandHandler : ICommandHandler<CreateUserCommand, Guid>
    {
        private readonly IUserRepository _users;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IUnitOfWork _uow;
        private readonly IRoleRepository _roleRepository;

        public CreateUserCommandHandler(
            IUserRepository users,
            IPasswordHasher passwordHasher,
            IUnitOfWork uow,
            IRoleRepository roleRepository)
        {
            _users = users;
            _passwordHasher = passwordHasher;
            _uow = uow;
            _roleRepository = roleRepository;
        }

        public async Task<Result<Guid>> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            if (await _users.ExistsByEmailAsync(request.Email, cancellationToken))
                throw new InvalidOperationException("Email already registered.");

            var user =  User.Register(
                request.Email,
                _passwordHasher.Hash(request.Password),
                request.FirstName,
                request.LastName,
                request.Phone);
            

            var userId = await _users.AddAsync(user, cancellationToken);
            var defaultRoleId = await _roleRepository.GetGuidDefaultUser();

            await _roleRepository.AddUserRole(new UserRole { RoleId = defaultRoleId, UserId = userId }, cancellationToken);

            await _uow.SaveChangesAsync(cancellationToken);

            return user.Id;
        }
    }
}
