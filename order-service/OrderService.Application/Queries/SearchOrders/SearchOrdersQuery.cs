using OrderService.Application.Abstractions.Messaging;
using OrderService.Domain.Contracts.Request;
using OrderService.Domain.Contracts.Response;

namespace OrderService.Application.Queries.SearchOrders
{
    public sealed record SearchOrdersQuery(SearchOrdersRequest Request) : IQuery<PagedResult<OrderDto>>;
}
