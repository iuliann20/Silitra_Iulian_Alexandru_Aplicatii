using OrderService.Application.Abstractions.Messaging;
using OrderService.Domain.Contracts.Request;

namespace OrderService.Application.Commands.PlaceOrder
{
    public sealed record PlaceOrderCommand(Guid UserId, PlaceOrderRequest Body) : ICommand<Guid>;
}
