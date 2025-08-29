using CartService.Application.Abstractions.Messaging;
using CartService.Domain.Repositories;
using CartService.Domain.Shared;

namespace CartService.Application.Commands.SetGuestQuantity
{
    public sealed class SetGuestQuantityCommandHandler : ICommandHandler<SetGuestQuantityCommand>
    {
        private readonly ICartRepository _carts;
        private readonly IProductSnapshotRepository _products;
        private readonly IUnitOfWork _uow;

        public SetGuestQuantityCommandHandler(ICartRepository carts, IProductSnapshotRepository products, IUnitOfWork uow)
        {
            _carts = carts; _products = products; _uow = uow;
        }
        public async Task<Result> Handle(SetGuestQuantityCommand request, CancellationToken cancellationToken)
        {
            var cart = await _carts.GetByGuestKeyAsync(request.GuestKey, cancellationToken) ?? throw new InvalidOperationException("Cart not found.");

            var product = await _products.GetByProductIdAsync(request.ProductId, cancellationToken) ?? throw new InvalidOperationException("Product not found.");

            cart.SetQuantity(request.ProductId, request.Quantity, product.StockQuantity);

            await _uow.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}
