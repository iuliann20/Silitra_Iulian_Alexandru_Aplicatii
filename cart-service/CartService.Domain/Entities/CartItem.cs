using CartService.Domain.Primitives;
using System.ComponentModel.DataAnnotations.Schema;

namespace CartService.Domain.Entities
{
    public sealed class CartItem : Entity
    {
        private CartItem() : base(Guid.NewGuid()) { }
        public CartItem(Guid cartId, Guid productId, string name, decimal unitPrice, int quantity) : base(Guid.NewGuid())
        {
            CartId = cartId;
            ProductId = productId;
            ProductName = name;
            UnitPrice = unitPrice;
            Quantity = quantity;
        }

        public Guid CartId { get; private set; }
        public Guid ProductId { get; private set; }
        public string ProductName { get; private set; } = default!;
        public decimal UnitPrice { get; private set; }
        public int Quantity { get; private set; }

        public void SetQuantity(int qty)
        {
            if (qty <= 0) throw new InvalidOperationException("Quantity must be positive.");
            Quantity = qty;
        }

        public void UpdateSnapshot(string name, decimal unitPrice)
        {
            ProductName = name;
            UnitPrice = unitPrice;
        }
    }
}
