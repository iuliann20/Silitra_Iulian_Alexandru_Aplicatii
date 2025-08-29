using CartService.Application.Abstractions.Messaging;
using MediatR;

namespace CartService.Application.Commands.MergeCart
{
    public sealed record MergeCartCommand(Guid UserId, string GuestKey) : ICommand;
}
