using PaymentService.Application.Abstractions.Messaging;
using PaymentService.Domain.Contracts.Request;

namespace PaymentService.Application.Commands.ConfirmPayment
{
    public sealed record ConfirmPaymentCommand(Guid OrderId, ConfirmPaymentRequest Body) : ICommand;
}
