using PaymentService.Domain.Events.Payment;
using PaymentService.Domain.Events.Payment.IntegrationEvents;
using PaymentService.Domain.Primitives;

namespace PaymentService.Persistence.Outbox
{
    internal static class DomainEventMapper
    {
        public static IEnumerable<object> Map(IDomainEvent @event)
        {
            var now = DateTime.UtcNow;

            return @event switch
            {
                PaymentSucceededDomainEvent e => new object[] {
                new PaymentSucceededIntegrationEvent(e.OrderId, e.PaymentId.ToString(), e.Amount, e.Currency, now)
            },
                PaymentFailedDomainEvent e => new object[] {
                new PaymentFailedIntegrationEvent(e.OrderId, e.Reason, now)
            },
                _ => Array.Empty<object>()
            };
        }
    }
}
