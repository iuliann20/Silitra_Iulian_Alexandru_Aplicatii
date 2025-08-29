using UserService.Application.Abstractions.Messaging;
using UserService.Domain.Repositories;
using UserService.Domain.Shared;

namespace UserService.Application.Queries.Roles.GetUserRoles
{
    public sealed class GetUserRolesQueryHandler : IQueryHandler<GetUserRolesQuery, IReadOnlyList<string>>
    {
        private readonly IUserRepository _users;
        public GetUserRolesQueryHandler(IUserRepository users) => _users = users;
        public async Task<Result<IReadOnlyList<string>>> Handle(GetUserRolesQuery request, CancellationToken cancellationToken)
        {
            var response = await _users.GetRoleNamesAsync(request.UserId, cancellationToken);

            return Result.Success(response);
        }
    }
}
