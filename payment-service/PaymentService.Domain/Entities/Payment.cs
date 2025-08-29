using PaymentService.Domain.Enums;
using PaymentService.Domain.Events.Payment;
using PaymentService.Domain.Primitives;

namespace PaymentService.Domain.Entities
{
    public sealed class Payment : AggregateRoot
    {
        private Payment() : base(Guid.NewGuid()) { }

        private Payment(Guid orderId, Guid userId, decimal amount, string currency, string? description) : base(Guid.NewGuid())
        {
            OrderId = orderId;
            UserId = userId;
            Amount = amount;
            Currency = currency;
            Description = description;
            Status = PaymentStatus.Pending;
            CreatedAtUtc = DateTime.UtcNow;
            UpdatedAtUtc = CreatedAtUtc;
            Reference = $"PAY-{CreatedAtUtc:yyyyMMddHHmmss}-{Id.ToString()[..8]}";
        }

        public static Payment Create(Guid orderId, Guid userId, decimal amount, string currency, string? description)
        {
            if (orderId == Guid.Empty) throw new InvalidOperationException("OrderId required.");
            if (userId == Guid.Empty) throw new InvalidOperationException("UserId required.");
            if (amount <= 0) throw new InvalidOperationException("Amount must be positive.");
            if (string.IsNullOrWhiteSpace(currency)) throw new InvalidOperationException("Currency required.");
            return new Payment(orderId, userId, amount, currency, description);
        }

        public Guid OrderId { get; private set; }
        public Guid UserId { get; private set; }
        public string Reference { get; private set; } = default!;
        public decimal Amount { get; private set; }
        public string Currency { get; private set; } = default!;
        public string? Description { get; private set; }
        public PaymentStatus Status { get; private set; }
        public string? ProviderPaymentId { get; private set; }
        public string? FailureReason { get; private set; }
        public DateTime CreatedAtUtc { get; private set; }
        public DateTime UpdatedAtUtc { get; private set; }

        public void Succeed(string providerPaymentId)
        {
            if (Status is PaymentStatus.Succeeded or PaymentStatus.Refunded) return;
            if (Status is PaymentStatus.Cancelled) throw new InvalidOperationException("Payment is cancelled.");
            Status = PaymentStatus.Succeeded;
            ProviderPaymentId = providerPaymentId;
            UpdatedAtUtc = DateTime.UtcNow;
            RaiseDomainEvent(new PaymentSucceededDomainEvent(OrderId, Id, Amount, Currency, ProviderPaymentId!));
        }

        public void Fail(string reason)
        {
            if (Status is PaymentStatus.Succeeded or PaymentStatus.Refunded) throw new InvalidOperationException("Already succeeded.");
            Status = PaymentStatus.Failed;
            FailureReason = reason;
            UpdatedAtUtc = DateTime.UtcNow;
            RaiseDomainEvent(new PaymentFailedDomainEvent(OrderId, Id, reason));
        }

        public void Cancel(string reason)
        {
            if (Status is PaymentStatus.Succeeded or PaymentStatus.Refunded) throw new InvalidOperationException("Already succeeded.");
            Status = PaymentStatus.Cancelled;
            FailureReason = reason;
            UpdatedAtUtc = DateTime.UtcNow;
        }
    }

}
