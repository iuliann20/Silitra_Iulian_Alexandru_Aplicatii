using OrderService.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderService.Domain.Contracts.Response
{
    public sealed class OrderDto
    {
        public Guid Id { get; init; }
        public string OrderNumber { get; init; } = default!;
        public Guid UserId { get; init; }
        public OrderStatus Status { get; init; }
        public DateTime CreatedAtUtc { get; init; }
        public string? PaymentId { get; init; }
        public decimal Total { get; init; }

        public AddressDto ShippingAddress { get; init; } = default!;
        public IReadOnlyList<OrderItemDto> Items { get; init; } = Array.Empty<OrderItemDto>();

    }
}
