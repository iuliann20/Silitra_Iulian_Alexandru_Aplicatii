using OrderService.Application.Abstractions.Messaging;
using OrderService.Domain.Contracts.Response;
using OrderService.Domain.Repositories;
using OrderService.Domain.Shared;

namespace OrderService.Application.Queries.GetMyOrders
{
    public sealed class GetMyOrdersQueryHandler : IQueryHandler<GetMyOrdersQuery, PagedResult<OrderDto>>
    {
        private readonly IOrderRepository _orders;
        public GetMyOrdersQueryHandler(IOrderRepository orders) => _orders = orders;

        public async Task<Result<PagedResult<OrderDto>>> Handle(GetMyOrdersQuery request, CancellationToken cancellationToken)
        {
            var (items, total) = await _orders.GetForUserAsync(request.UserId, request.PageNumber, request.PageSize, cancellationToken);
            return new PagedResult<OrderDto>
            {
                Items = items.Select(o => new OrderDto
                {
                    Id = o.Id,
                    OrderNumber = o.OrderNumber,
                    UserId = o.UserId,
                    Status = o.Status,
                    CreatedAtUtc = o.CreatedAtUtc,
                    PaymentId = o.PaymentId,
                    Total = o.Total,
                    ShippingAddress = new AddressDto
                    {
                        FullName = o.ShippingAddress.FullName,
                        Phone = o.ShippingAddress.Phone,
                        Line1 = o.ShippingAddress.Line1,
                        Line2 = o.ShippingAddress.Line2,
                        City = o.ShippingAddress.City,
                        Region = o.ShippingAddress.Region,
                        PostalCode = o.ShippingAddress.PostalCode,
                        Country = o.ShippingAddress.Country
                    },
                    Items = o.Items.Select(i => new OrderItemDto
                    {
                        ProductId = i.ProductId,
                        ProductName = i.ProductName,
                        UnitPrice = i.UnitPrice,
                        Quantity = i.Quantity
                    }).ToList()
                }).ToList(),
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                TotalCount = total
            };
        }
    }
}
