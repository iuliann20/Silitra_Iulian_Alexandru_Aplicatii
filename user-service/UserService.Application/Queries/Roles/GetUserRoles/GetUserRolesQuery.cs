using UserService.Application.Abstractions.Messaging;

namespace UserService.Application.Queries.Roles.GetUserRoles
{
    public sealed record GetUserRolesQuery(Guid UserId) : IQuery<IReadOnlyList<string>>;
}
