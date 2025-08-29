using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderService.Domain.Contracts.Request
{
    public sealed class PlaceOrderRequest
    {
        public List<OrderLine> Items { get; set; } = new();
        public ShippingAddress Address { get; set; } = new();
    }
}
