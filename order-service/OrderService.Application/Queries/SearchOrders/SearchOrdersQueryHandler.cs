using OrderService.Application.Abstractions.Messaging;
using OrderService.Domain.Contracts.Response;
using OrderService.Domain.Repositories;
using OrderService.Domain.Shared;

namespace OrderService.Application.Queries.SearchOrders
{
    public sealed class SearchOrdersQueryHandler : IQueryHandler<SearchOrdersQuery, PagedResult<OrderDto>>
    {
        private readonly IOrderRepository _orders;
        public SearchOrdersQueryHandler(IOrderRepository orders) => _orders = orders;

        public async Task<Result<PagedResult<OrderDto>>> Handle(SearchOrdersQuery request, CancellationToken cancellationToken)
        {
            var r = request.Request;
            var (items, total) = await _orders.SearchAsync(r.UserId, r.Status, r.FromUtc, r.ToUtc, r.PageNumber, r.PageSize, cancellationToken);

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
                PageNumber = r.PageNumber,
                PageSize = r.PageSize,
                TotalCount = total
            };
        }
    }
}
