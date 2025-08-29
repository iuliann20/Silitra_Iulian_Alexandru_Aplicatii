using CartService.Application.Abstractions.Messaging;
using MediatR;

namespace CartService.Application.Commands.AddGuestItem
{
    public sealed record AddGuestItemCommand(string GuestKey, Guid ProductId, int Quantity) : ICommand;
}
