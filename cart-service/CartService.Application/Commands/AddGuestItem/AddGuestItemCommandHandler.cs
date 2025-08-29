using CartService.Application.Abstractions.Messaging;
using CartService.Domain.Entities;
using CartService.Domain.Repositories;
using CartService.Domain.Shared;

namespace CartService.Application.Commands.AddGuestItem
{
    public sealed class AddGuestItemCommandHandler : ICommandHandler<AddGuestItemCommand>
    {
        private readonly ICartRepository _carts;
        private readonly IProductSnapshotRepository _products;
        private readonly IUnitOfWork _uow;

        public AddGuestItemCommandHandler(ICartRepository carts, IProductSnapshotRepository products, IUnitOfWork uow)
        {
            _carts = carts; _products = products; _uow = uow;
        }

        public async Task<Result> Handle(AddGuestItemCommand request, CancellationToken cancellationToken)
        {
            var snapshot = await _products.GetByProductIdAsync(request.ProductId, cancellationToken)
                        ?? throw new InvalidOperationException("Product not found.");
            if (!snapshot.IsActive) throw new InvalidOperationException("Product is inactive.");
            if (snapshot.StockQuantity <= 0) throw new InvalidOperationException("Out of stock.");

            var cart = await _carts.GetByGuestKeyAsync(request.GuestKey, cancellationToken) ?? Cart.CreateGuest(request.GuestKey);
            if (cart.Id == default) await _carts.AddAsync(cart, cancellationToken);

            cart.AddOrIncrease(snapshot.ProductId, snapshot.Name, snapshot.Price, request.Quantity, snapshot.StockQuantity);

            await _uow.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }
    }
}
