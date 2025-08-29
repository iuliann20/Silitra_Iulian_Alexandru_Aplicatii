using CartService.Application.Abstractions.Messaging;

namespace CartService.Application.Commands.RemoveGuestItem
{
    public sealed record RemoveGuestItemCommand(string GuestKey, Guid ProductId) : ICommand;
}
