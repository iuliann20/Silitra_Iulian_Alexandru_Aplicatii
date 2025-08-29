using CartService.Domain.Contracts.Response;
using CartService.Domain.Events.Cart;
using CartService.Domain.Primitives;

namespace CartService.Domain.Entities
{
    public sealed class Cart : AggregateRoot
    {
        private Cart() : base(Guid.NewGuid()) { }

        public Cart(Guid userId) : base(Guid.NewGuid())
        {
            UserId = userId;
            UpdatedAtUtc = DateTime.UtcNow;
        }

        public static Cart CreateGuest(string guestKey)
        {
            if (string.IsNullOrWhiteSpace(guestKey))
                throw new InvalidOperationException("guestKey required.");

            return new Cart { GuestKey = guestKey, UpdatedAtUtc = DateTime.UtcNow };
        }

        public Guid UserId { get; private set; }         
        public string? GuestKey { get; private set; }    

        public DateTime UpdatedAtUtc { get; private set; } = DateTime.UtcNow;

        public byte[] RowVersion { get; private set; } = Array.Empty<byte>();

        private readonly List<CartItem> _items = new();
        public IReadOnlyCollection<CartItem> Items => _items;

        private void Touch() => UpdatedAtUtc = DateTime.UtcNow;

        private void RaiseUpdated()
        {
            var lines = _items.Select(i => new CartLineSnapshot(i.ProductId, i.Quantity)).ToList();
            RaiseDomainEvent(new CartUpdatedDomainEvent(UserId, GuestKey, lines, UpdatedAtUtc));
        }

        public void AddOrIncrease(Guid productId, string name, decimal unitPrice, int qty, int? maxStock = null)
        {
            if (qty <= 0) throw new InvalidOperationException("Quantity must be positive.");

            var existing = _items.FirstOrDefault(i => i.ProductId == productId);
            if (existing is null)
            {
                if (maxStock.HasValue && qty > maxStock.Value) qty = maxStock.Value;
                _items.Add(new CartItem(Id, productId, name, unitPrice, qty));
            }
            else
            {
                var newQty = existing.Quantity + qty;
                if (maxStock.HasValue && newQty > maxStock.Value) newQty = maxStock.Value;
                existing.SetQuantity(newQty);
                existing.UpdateSnapshot(name, unitPrice);
            }

            Touch();
            RaiseUpdated();
        }

        public void SetQuantity(Guid productId, int qty, int? maxStock = null)
        {
            if (qty <= 0) { Remove(productId); return; }

            var item = _items.FirstOrDefault(i => i.ProductId == productId)
                ?? throw new InvalidOperationException("Item not in cart.");

            if (maxStock.HasValue && qty > maxStock.Value) qty = maxStock.Value;

            item.SetQuantity(qty);
            Touch();
            RaiseUpdated();
        }

        public void Remove(Guid productId)
        {
            _items.RemoveAll(i => i.ProductId == productId);
            Touch();
            RaiseUpdated();
        }

        public void Clear()
        {
            _items.Clear();
            Touch();
            RaiseUpdated();
        }

        public decimal Total() => _items.Sum(i => i.UnitPrice * i.Quantity);
    }
}
