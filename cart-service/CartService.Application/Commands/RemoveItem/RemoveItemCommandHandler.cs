using CartService.Application.Abstractions.Messaging;
using CartService.Domain.Repositories;
using CartService.Domain.Shared;

namespace CartService.Application.Commands.RemoveItem
{
    public sealed class RemoveItemCommandHandler : ICommandHandler<RemoveItemCommand>
    {
        private readonly ICartRepository _carts;
        private readonly IUnitOfWork _uow;

        public RemoveItemCommandHandler(ICartRepository carts, IUnitOfWork uow)
        {
            _carts = carts;
            _uow = uow;
        }

        public async Task<Result> Handle(RemoveItemCommand request, CancellationToken cancellationToken)
        {
            var cart = await _carts.GetByUserIdAsync(request.UserId, cancellationToken) ?? throw new InvalidOperationException("Cart not found.");

            cart.Remove(request.ProductId);

            await _uow.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}
