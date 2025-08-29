using UserService.Application.Abstractions.Messaging;
using UserService.Domain.Entities;
using UserService.Domain.Repositories;
using UserService.Domain.Shared;

namespace UserService.Application.Queries.Users.GetById
{
    public sealed class GetUserByIdQueryHandler : IQueryHandler<GetProfileQuery, GetUserByIdResponse>
    {
        private readonly IUserRepository _users;

        public GetUserByIdQueryHandler(IUserRepository users)
        {
            _users = users;
        }

        public async Task<Result<GetUserByIdResponse>> Handle(GetProfileQuery request, CancellationToken cancellationToken)
        {
            var user = await _users.GetByIdAsync(request.UserId, cancellationToken);
            if (user is null)
                throw new ArgumentNullException(nameof(user), "User not found.");

            return Result.Success(new GetUserByIdResponse
            {
                Id = user.Id,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Phone = user.PhoneNumber,
                CreatedAt = user.CreatedAt,
                IsActive = user.IsActive
            });
        }
    }
}
