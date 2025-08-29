using OrderService.Domain.Primitives;
using System.ComponentModel.DataAnnotations.Schema;

namespace OrderService.Domain.Entities
{
    public sealed class OrderItem : Entity
    {
        private OrderItem() : base(Guid.NewGuid()) { }

        public OrderItem(Guid productId, string name, decimal unitPrice, int quantity) : base(Guid.NewGuid())
        {
            ProductId = productId;
            ProductName = name;
            UnitPrice = unitPrice;
            Quantity = quantity;
        }

        public Guid OrderId { get; private set; }
        public Guid ProductId { get; private set; }
        public string ProductName { get; private set; } = default!;
        public decimal UnitPrice { get; private set; }
        public int Quantity { get; private set; }

        public decimal LineTotal => UnitPrice * Quantity;
    }
}
