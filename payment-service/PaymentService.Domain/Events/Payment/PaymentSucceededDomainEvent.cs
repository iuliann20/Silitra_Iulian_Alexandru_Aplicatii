using PaymentService.Domain.Primitives;

namespace PaymentService.Domain.Events.Payment
{
    public sealed record PaymentSucceededDomainEvent(Guid OrderId, Guid PaymentId, decimal Amount, string Currency, string ProviderPaymentId) : IDomainEvent;
}
