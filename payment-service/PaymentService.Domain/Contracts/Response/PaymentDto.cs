using PaymentService.Domain.Enums;

namespace PaymentService.Domain.Contracts.Response
{

    public sealed class PaymentDto
    {
        public Guid Id { get; init; }
        public string Reference { get; init; } = default!;
        public Guid OrderId { get; init; }
        public Guid UserId { get; init; }
        public decimal Amount { get; init; }
        public string Currency { get; init; } = default!;
        public PaymentStatus Status { get; init; }
        public string? ProviderPaymentId { get; init; }
        public string? FailureReason { get; init; }
        public DateTime CreatedAtUtc { get; init; }
    }
}
