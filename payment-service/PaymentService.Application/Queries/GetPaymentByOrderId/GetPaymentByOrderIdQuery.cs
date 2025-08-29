using PaymentService.Application.Abstractions.Messaging;
using PaymentService.Domain.Contracts.Response;

namespace PaymentService.Application.Queries.GetPaymentByOrderId
{
    public sealed record GetPaymentByOrderIdQuery(Guid OrderId) : IQuery<PaymentDto>;
}
