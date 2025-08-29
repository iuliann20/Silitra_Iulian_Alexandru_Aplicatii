using OrderService.Application.Abstractions.Messaging;
using OrderService.Domain.Entities;
using OrderService.Domain.Repositories;
using OrderService.Domain.Shared;
using OrderService.Domain.ValueObjects;

namespace OrderService.Application.Commands.PlaceOrder
{
    public sealed class PlaceOrderCommandHandler : ICommandHandler<PlaceOrderCommand, Guid>
    {
        private readonly IOrderRepository _orders;
        private readonly IProductSnapshotRepository _products;
        private readonly IUnitOfWork _uow;

        public PlaceOrderCommandHandler(IOrderRepository orders, IProductSnapshotRepository products, IUnitOfWork uow)
        {
            _orders = orders;
            _products = products;
            _uow = uow;
        }

        public async Task<Result<Guid>> Handle(PlaceOrderCommand request, CancellationToken cancellationToken)
        {
            var body = request.Body;

            var items = new List<OrderItem>();
            foreach (var line in body.Items)
            {
                var snap = await _products.GetByProductIdAsync(line.ProductId, cancellationToken)
                           ?? throw new InvalidOperationException($"Product {line.ProductId} not found.");
                if (!snap.IsActive) throw new InvalidOperationException($"Product {snap.Name} inactive.");
                if (snap.StockQuantity < line.Quantity) throw new InvalidOperationException($"Insufficient stock for {snap.Name}.");

                items.Add(new OrderItem(snap.ProductId, snap.Name, snap.Price, line.Quantity));
            }

            var addr = body.Address;
            var shipping = new OrderAddress(addr.FullName, addr.Phone, addr.Line1, addr.Line2, addr.City, addr.Region, addr.PostalCode, addr.Country);

            var order = Order.Create(request.UserId, shipping, items);

            await _orders.AddAsync(order, cancellationToken);
            await _uow.SaveChangesAsync(cancellationToken); 

            return Result.Success(order.Id);
        }
    }
}
