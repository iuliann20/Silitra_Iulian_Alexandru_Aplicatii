using PaymentService.Domain.Primitives;

namespace PaymentService.Domain.Events.Payment
{
    public sealed record PaymentFailedDomainEvent(Guid OrderId, Guid PaymentId, string Reason) : IDomainEvent;
}
