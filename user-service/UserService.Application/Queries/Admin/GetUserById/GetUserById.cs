using UserService.Application.Abstractions.Messaging;
using UserService.Domain.Shared.Request;

namespace UserService.Application.Queries.Admin.GetUserById
{
    public sealed record GetUserByIdQuery(Guid UserId) : IQuery<UserAdminDto>;
}
