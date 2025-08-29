using CartService.Application.Abstractions.Messaging;

namespace CartService.Application.Commands.SetQuantity
{
    public sealed record SetQuantityCommand(Guid UserId, Guid ProductId, int Quantity) : ICommand;
}
