using CartService.Application.Abstractions.Messaging;
using CartService.Domain.Repositories;
using CartService.Domain.Shared;

namespace CartService.Application.Commands.ClearCart
{
    public sealed class ClearCartCommandHandler : ICommandHandler<ClearCartCommand>
    {
        private readonly ICartRepository _carts;
        private readonly IUnitOfWork _uow;

        public ClearCartCommandHandler(ICartRepository carts, IUnitOfWork uow)
        {
            _carts = carts;
            _uow = uow;
        }

        public async Task<Result> Handle(ClearCartCommand request, CancellationToken cancellationToken)
        {
            var cart = await _carts.GetByUserIdAsync(request.UserId, cancellationToken) ?? new Domain.Entities.Cart(request.UserId);

            cart.Clear();

            await _uow.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}
