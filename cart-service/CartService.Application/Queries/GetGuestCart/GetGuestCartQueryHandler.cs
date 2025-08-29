using CartService.Application.Abstractions.Messaging;
using CartService.Domain.Contracts.Response;
using CartService.Domain.Entities;
using CartService.Domain.Repositories;
using CartService.Domain.Shared;

namespace CartService.Application.Queries.GetGuestCart
{
    public sealed class GetGuestCartQueryHandler : IQueryHandler<GetGuestCartQuery, CartDto>
    {
        private readonly ICartRepository _carts;
        public GetGuestCartQueryHandler(ICartRepository carts) => _carts = carts;

        public async Task<Result<CartDto>> Handle(GetGuestCartQuery request, CancellationToken cancellationToken)
        {
            var cart = await _carts.GetByGuestKeyAsync(request.GuestKey, cancellationToken) ?? Cart.CreateGuest(request.GuestKey);
            return new CartDto
            {
                UserId = cart.UserId,
                UpdatedAtUtc = cart.UpdatedAtUtc,
                Items = cart.Items.Select(i => new CartItemDto
                {
                    ProductId = i.ProductId,
                    ProductName = i.ProductName,
                    UnitPrice = i.UnitPrice,
                    Quantity = i.Quantity
                }).ToList()
            };
        }
    }
}
