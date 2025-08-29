using UserService.Application.Abstractions.Messaging;
using UserService.Domain.Repositories;
using UserService.Domain.Shared;
using UserService.Domain.Shared.Request;

namespace UserService.Application.Queries.Admin.GetUserById
{
    public sealed class GetUserByIdQueryHandler : IQueryHandler<GetUserByIdQuery, UserAdminDto>
    {
        private readonly IUserRepository _users;
        public GetUserByIdQueryHandler(IUserRepository users) => _users = users;
        public async Task<Result<UserAdminDto>> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
        {
            var u = await _users.GetByIdAsync(request.UserId, cancellationToken)
                ?? throw new InvalidOperationException("User not found.");

            return Result.Create(new UserAdminDto
            {
                Id = u.Id,
                Email = u.Email,
                FirstName = u.FirstName,
                LastName = u.LastName,
                Phone = u.PhoneNumber,
                CreatedAt = u.CreatedAt,
                IsActive = u.IsActive
            });
        }
    }
}
