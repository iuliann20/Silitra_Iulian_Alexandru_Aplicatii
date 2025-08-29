using UserService.Application.Abstractions.Messaging;
using UserService.Domain.Repositories;
using UserService.Domain.Shared;
using UserService.Domain.Shared.Request;

namespace UserService.Application.Queries.Admin.SearchUsers
{
    public sealed class SearchUsersQueryHandler : IQueryHandler<SearchUsersQuery, PagedResult<UserAdminDto>>
    {
        private readonly IUserRepository _users;
        public SearchUsersQueryHandler(IUserRepository users) => _users = users;

        public async Task<Result<PagedResult<UserAdminDto>>> Handle(SearchUsersQuery request, CancellationToken cancellationToken)
        {
            var r = request.Request;

            var (items, total) = await _users.SearchAsync(
                r.Email, r.Name, r.IsActive,
                r.CreatedFromUtc, r.CreatedToUtc,
                r.SortBy, string.Equals(r.SortOrder, "desc", StringComparison.OrdinalIgnoreCase),
                r.PageNumber, r.PageSize, cancellationToken);

            var mapped = items.Select(u => new UserAdminDto
            {
                Id = u.Id,
                Email = u.Email,
                FirstName = u.FirstName,
                LastName = u.LastName,
                Phone = u.PhoneNumber,
                CreatedAt = u.CreatedAt,
                IsActive = u.IsActive
            }).ToList();

            return Result.Create(new PagedResult<UserAdminDto>
            {
                Items = mapped,
                PageNumber = r.PageNumber,
                PageSize = r.PageSize,
                TotalCount = total
            });
        }
    }
}
