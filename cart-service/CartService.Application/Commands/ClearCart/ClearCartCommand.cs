using CartService.Application.Abstractions.Messaging;

namespace CartService.Application.Commands.ClearCart
{
    public sealed record ClearCartCommand(Guid UserId) : ICommand;
}
