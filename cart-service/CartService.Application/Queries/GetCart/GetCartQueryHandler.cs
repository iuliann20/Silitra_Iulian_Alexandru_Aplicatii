using CartService.Application.Abstractions.Messaging;
using CartService.Domain.Contracts.Response;
using CartService.Domain.Repositories;
using CartService.Domain.Shared;

namespace CartService.Application.Queries.GetCart
{
    public sealed class GetCartQueryHandler : IQueryHandler<GetCartQuery, CartDto>
    {
        private readonly ICartRepository _carts;
        public GetCartQueryHandler(ICartRepository carts) => _carts = carts;

        public async Task<Result<CartDto>> Handle(GetCartQuery request, CancellationToken cancellationToken)
        {
            var cart = await _carts.GetByUserIdAsync(request.UserId, cancellationToken) ?? new Domain.Entities.Cart(request.UserId);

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
