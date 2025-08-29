using OrderService.Domain.Contracts.Response;
using OrderService.Domain.Enums;
using OrderService.Domain.Events;
using OrderService.Domain.Primitives;
using OrderService.Domain.ValueObjects;

namespace OrderService.Domain.Entities
{
    public sealed class Order : AggregateRoot
    {
        private readonly List<OrderItem> _items = new();

        private Order() : base(Guid.NewGuid()) { }

        private Order(Guid userId, OrderAddress shippingAddress, IEnumerable<OrderItem> items) : base(Guid.NewGuid())
        {
            UserId = userId;
            ShippingAddress = shippingAddress;
            _items = items.ToList();
            Status = OrderStatus.PendingPayment;
            CreatedAtUtc = DateTime.UtcNow;
            UpdatedAtUtc = CreatedAtUtc;
            OrderNumber = $"ORD-{CreatedAtUtc:yyyyMMddHHmmss}-{Id.ToString()[..8]}";

            RaiseDomainEvent(new OrderPlacedDomainEvent(Id, UserId, _items.Select(i => new OrderItemSnapshot(i.ProductId, i.Quantity)).ToList()));
        }

        public static Order Create(Guid userId, OrderAddress address, IEnumerable<OrderItem> items)
        {
            if (userId == Guid.Empty) throw new InvalidOperationException("UserId required.");
            var list = items.ToList();
            if (list.Count == 0) throw new InvalidOperationException("At least one item.");
            if (list.Any(i => i.Quantity <= 0)) throw new InvalidOperationException("Invalid quantity.");

            return new Order(userId, address, list);
        }

        public Guid UserId { get; private set; }
        public string OrderNumber { get; private set; } = default!;
        public OrderStatus Status { get; private set; }
        public DateTime CreatedAtUtc { get; private set; }
        public DateTime UpdatedAtUtc { get; private set; }
        public string? PaymentId { get; private set; }

        public OrderAddress ShippingAddress { get; private set; } = default!;
        public IReadOnlyCollection<OrderItem> Items => _items;

        public decimal Total => _items.Sum(i => i.LineTotal);

        public void MarkPaid(string paymentId)
        {
            if (Status == OrderStatus.Cancelled) throw new InvalidOperationException("Order cancelled.");
            Status = OrderStatus.Paid;
            PaymentId = paymentId;
            UpdatedAtUtc = DateTime.UtcNow;

            RaiseDomainEvent(new OrderPaidDomainEvent(Id, UserId, _items.Select(i => new OrderItemSnapshot(i.ProductId, i.Quantity)).ToList()));
        }

        public void Cancel(string reason)
        {
            if (Status == OrderStatus.Paid) throw new InvalidOperationException("Already paid.");
            Status = OrderStatus.Cancelled;
            UpdatedAtUtc = DateTime.UtcNow;

            RaiseDomainEvent(new OrderCancelledDomainEvent(Id, _items.Select(i => new OrderItemSnapshot(i.ProductId, i.Quantity)).ToList(), reason));
        }
    }
}
