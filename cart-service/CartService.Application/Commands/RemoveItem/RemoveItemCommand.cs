using CartService.Application.Abstractions.Messaging;

namespace CartService.Application.Commands.RemoveItem
{
    public sealed record RemoveItemCommand(Guid UserId, Guid ProductId) : ICommand;
}
