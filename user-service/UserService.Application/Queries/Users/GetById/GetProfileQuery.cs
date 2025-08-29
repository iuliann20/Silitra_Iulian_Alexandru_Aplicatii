using UserService.Application.Abstractions.Messaging;
using UserService.Domain.Entities;

namespace UserService.Application.Queries.Users.GetById
{
    public sealed record GetProfileQuery(Guid UserId) : IQuery<GetUserByIdResponse>;

}
