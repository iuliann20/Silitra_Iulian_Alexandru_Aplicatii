using CartService.Application.Abstractions.Messaging;
using CartService.Domain.Repositories;
using CartService.Domain.Shared;

namespace CartService.Application.Commands.SetQuantity
{
    public sealed class SetQuantityCommandHandler : ICommandHandler<SetQuantityCommand>
    {
        private readonly ICartRepository _carts;
        private readonly IProductSnapshotRepository _products;
        private readonly IUnitOfWork _uow;

        public SetQuantityCommandHandler(ICartRepository carts, IProductSnapshotRepository products, IUnitOfWork uow)
        {
            _carts = carts; _products = products; _uow = uow;
        }

        public async Task<Result> Handle(SetQuantityCommand request, CancellationToken cancellationToken)
        {
            var product = await _products.GetByProductIdAsync(request.ProductId, cancellationToken)
                      ?? throw new InvalidOperationException("Product not found.");

            var cart = await _carts.GetByUserIdAsync(request.UserId, cancellationToken) ?? throw new InvalidOperationException("Cart not found.");
            cart.SetQuantity(product.ProductId, request.Quantity, product.StockQuantity);

            await _uow.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}
