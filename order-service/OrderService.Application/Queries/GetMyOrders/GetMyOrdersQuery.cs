using OrderService.Application.Abstractions.Messaging;
using OrderService.Domain.Contracts.Response;

namespace OrderService.Application.Queries.GetMyOrders
{
    public sealed record GetMyOrdersQuery(Guid UserId, int PageNumber, int PageSize) : IQuery<PagedResult<OrderDto>>;
}
