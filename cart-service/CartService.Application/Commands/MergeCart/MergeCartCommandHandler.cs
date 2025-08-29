using CartService.Application.Abstractions.Messaging;
using CartService.Domain.Entities;
using CartService.Domain.Repositories;
using CartService.Domain.Shared;

namespace CartService.Application.Commands.MergeCart
{
    public sealed class MergeCartCommandHandler : ICommandHandler<MergeCartCommand>
    {
        private readonly ICartRepository _carts;
        private readonly IProductSnapshotRepository _products;
        private readonly IUnitOfWork _uow;

        public MergeCartCommandHandler(ICartRepository carts, IProductSnapshotRepository products, IUnitOfWork uow)
        {
            _carts = carts;
            _products = products;
            _uow = uow;
        }
        public async Task<Result> Handle(MergeCartCommand request, CancellationToken cancellationToken)
        {
            var guest = await _carts.GetByGuestKeyAsync(request.GuestKey, cancellationToken);
            if (guest is null || guest.Items.Count == 0) return Result.Success();

            var userCart = await _carts.GetByUserIdAsync(request.UserId, cancellationToken) ?? new Cart(request.UserId);
            if (userCart.Id == default) await _carts.AddAsync(userCart, cancellationToken);

            foreach (var item in guest.Items)
            {
                var snap = await _products.GetByProductIdAsync(item.ProductId, cancellationToken);
                var maxStock = snap?.StockQuantity;
                var name = snap?.Name ?? item.ProductName;
                var price = snap?.Price ?? item.UnitPrice;

                userCart.AddOrIncrease(item.ProductId, name, price, item.Quantity, maxStock);
            }

            guest.Clear();
            await _carts.RemoveAsync(guest, cancellationToken);

            await _uow.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }
    }
}
