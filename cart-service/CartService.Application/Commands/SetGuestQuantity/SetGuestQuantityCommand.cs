using CartService.Application.Abstractions.Messaging;

namespace CartService.Application.Commands.SetGuestQuantity
{
    public sealed record SetGuestQuantityCommand(string GuestKey, Guid ProductId, int Quantity) : ICommand;
}
