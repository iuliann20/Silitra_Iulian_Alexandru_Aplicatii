using CartService.Application.Abstractions.Messaging;
using CartService.Domain.Contracts.Response;

namespace CartService.Application.Queries.GetCart
{
    public sealed record GetCartQuery(Guid UserId) : IQuery<CartDto>;
}
