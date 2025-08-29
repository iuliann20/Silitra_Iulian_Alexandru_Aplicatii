using OrderService.Application.Abstractions.Messaging;
using OrderService.Domain.Contracts.Response;

namespace OrderService.Application.Queries.GetOrderById
{
    public sealed record GetOrderByIdQuery(Guid RequestorUserId, bool IsAdmin, Guid OrderId) : IQuery<OrderDto>;
}
