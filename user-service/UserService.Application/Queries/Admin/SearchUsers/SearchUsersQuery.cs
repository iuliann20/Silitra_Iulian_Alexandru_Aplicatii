using UserService.Application.Abstractions.Messaging;
using UserService.Domain.Shared.Request;

namespace UserService.Application.Queries.Admin.SearchUsers
{
    public sealed record SearchUsersQuery(SearchUsersRequest Request)
    : IQuery<PagedResult<UserAdminDto>>;
}
