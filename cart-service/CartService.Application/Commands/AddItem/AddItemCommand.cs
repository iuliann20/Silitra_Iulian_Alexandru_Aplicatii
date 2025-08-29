using CartService.Application.Abstractions.Messaging;
using MediatR;

namespace CartService.Application.Commands.AddItem
{
    public sealed record AddItemCommand(Guid UserId, Guid ProductId, int Quantity) : ICommand;
}
