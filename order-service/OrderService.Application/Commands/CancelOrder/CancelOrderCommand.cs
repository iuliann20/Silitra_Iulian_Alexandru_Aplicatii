using OrderService.Application.Abstractions.Messaging;

namespace OrderService.Application.Commands.CancelOrder
{
    public sealed record CancelOrderCommand(Guid UserId, Guid OrderId, string Reason) : ICommand;
}
