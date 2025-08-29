using CartService.Application.Abstractions.Messaging;
using CartService.Domain.Contracts.Response;

namespace CartService.Application.Queries.GetGuestCart
{
    public sealed record GetGuestCartQuery(string GuestKey) : IQuery<CartDto>;
}
