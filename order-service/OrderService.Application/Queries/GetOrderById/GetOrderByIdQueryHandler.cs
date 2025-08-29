using OrderService.Application.Abstractions.Messaging;
using OrderService.Domain.Contracts.Response;
using OrderService.Domain.Repositories;
using OrderService.Domain.Shared;

namespace OrderService.Application.Queries.GetOrderById
{
    public sealed class GetOrderByIdQueryHandler : IQueryHandler<GetOrderByIdQuery, OrderDto>
    {
        private readonly IOrderRepository _orders;
        public GetOrderByIdQueryHandler(IOrderRepository orders) => _orders = orders;

        public async Task<Result<OrderDto>> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
        {
            var order = await _orders.GetByIdAsync(request.OrderId, cancellationToken) ?? throw new InvalidOperationException("Order not found.");
            if (!request.IsAdmin && order.UserId != request.RequestorUserId) throw new UnauthorizedAccessException();

            return new OrderDto
            {
                Id = order.Id,
                OrderNumber = order.OrderNumber,
                UserId = order.UserId,
                Status = order.Status,
                CreatedAtUtc = order.CreatedAtUtc,
                PaymentId = order.PaymentId,
                Total = order.Total,
                ShippingAddress = new AddressDto
                {
                    FullName = order.ShippingAddress.FullName,
                    Phone = order.ShippingAddress.Phone,
                    Line1 = order.ShippingAddress.Line1,
                    Line2 = order.ShippingAddress.Line2,
                    City = order.ShippingAddress.City,
                    Region = order.ShippingAddress.Region,
                    PostalCode = order.ShippingAddress.PostalCode,
                    Country = order.ShippingAddress.Country
                },
                Items = order.Items.Select(i => new OrderItemDto
                {
                    ProductId = i.ProductId,
                    ProductName = i.ProductName,
                    UnitPrice = i.UnitPrice,
                    Quantity = i.Quantity
                }).ToList()
            };
        }
    }
}
