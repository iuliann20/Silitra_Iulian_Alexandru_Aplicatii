using OrderService.Application.Abstractions.Messaging;
using OrderService.Domain.Repositories;
using OrderService.Domain.Shared;

namespace OrderService.Application.Commands.CancelOrder
{
    public sealed class CancelOrderCommandHandler : ICommandHandler<CancelOrderCommand>
    {

        private readonly IOrderRepository _orders;
        private readonly IUnitOfWork _uow;
        public CancelOrderCommandHandler(IOrderRepository orders, IUnitOfWork uow)
        {
            _orders = orders;
            _uow = uow;
        }

        public async Task<Result> Handle(CancelOrderCommand request, CancellationToken cancellationToken)
        {
            var order = await _orders.GetByIdAsync(request.OrderId, cancellationToken) ?? throw new InvalidOperationException("Order not found.");

            if (order.UserId != request.UserId) throw new UnauthorizedAccessException();

            order.Cancel(request.Reason);

            await _uow.SaveChangesAsync(cancellationToken); 

            return Result.Success();
        }
    }
}
