using CartService.Application.Abstractions.Messaging;
using CartService.Domain.Repositories;
using CartService.Domain.Shared;

namespace CartService.Application.Commands.RemoveGuestItem
{
    public sealed class RemoveGuestItemCommandHandler : ICommandHandler<RemoveGuestItemCommand>
    {
        private readonly ICartRepository _carts;
        private readonly IUnitOfWork _uow;

        public RemoveGuestItemCommandHandler(ICartRepository carts, IUnitOfWork uow)
        {
            _carts = carts;
            _uow = uow;
        }

        public async Task<Result> Handle(RemoveGuestItemCommand request, CancellationToken cancellationToken)
        {
            var cart = await _carts.GetByGuestKeyAsync(request.GuestKey, cancellationToken) ?? throw new InvalidOperationException("Cart not found.");

            cart.Remove(request.ProductId);

            await _uow.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}
