using CartService.Application.Abstractions.Messaging;
using CartService.Domain.Repositories;
using CartService.Domain.Shared;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CartService.Application.Commands.AddItem
{
    public sealed class AddItemCommandHandler : ICommandHandler<AddItemCommand>
    {
        private readonly ICartRepository _carts;
        private readonly IProductSnapshotRepository _products;
        private readonly IUnitOfWork _uow;

        public AddItemCommandHandler(ICartRepository carts, IProductSnapshotRepository products, IUnitOfWork uow)
        {
            _carts = carts; _products = products; _uow = uow;
        }

        public async Task<Result> Handle(AddItemCommand request, CancellationToken cancellationToken)
        {
            var product = await _products.GetByProductIdAsync(request.ProductId, cancellationToken)
                          ?? throw new InvalidOperationException("Product not found.");

            if (!product.IsActive) throw new InvalidOperationException("Product is inactive.");
            if (product.StockQuantity <= 0) throw new InvalidOperationException("Out of stock.");

            const int maxAttempts = 2;
            for (var attempt = 1; attempt <= maxAttempts; attempt++)
            {
                var cart = await _carts.GetByUserIdAsync(request.UserId, cancellationToken);
                if (cart is null)
                {
                    cart = new Domain.Entities.Cart(request.UserId);
                    cart.Id = Guid.Empty;
                }

                cart.AddOrIncrease(product.ProductId, product.Name, product.Price, request.Quantity, product.StockQuantity);

                if (cart.Id == default)
                {
                    cart.Id = Guid.NewGuid();
                    await _carts.AddAsync(cart, cancellationToken);
                }

                try
                {
                    await _uow.SaveChangesAsync(cancellationToken);
                    return Result.Success();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (attempt == maxAttempts) throw;
                }
            }

            return Result.Failure(new Error("Error", "Could not add item due to concurrent updates."));
        }
    }
}
