using MediatR;
using PaymentService.Application.Abstractions.Messaging;
using PaymentService.Domain.Repositories;
using PaymentService.Domain.Shared;

namespace PaymentService.Application.Commands.ConfirmPayment
{
    public sealed class ConfirmPaymentCommandHandler : ICommandHandler<ConfirmPaymentCommand>
    {
        private readonly IPaymentRepository _payments;
        private readonly IUnitOfWork _uow;

        public ConfirmPaymentCommandHandler(IPaymentRepository payments, IUnitOfWork uow)
        {
            _payments = payments; _uow = uow;
        }

        public async Task<Result> Handle(ConfirmPaymentCommand request, CancellationToken cancellationToken)
        {
            var payment = await _payments.GetByOrderIdAsync(request.OrderId, cancellationToken) ?? throw new InvalidOperationException("Payment not found.");

            if (request.Body.Succeed)
                payment.Succeed(request.Body.ProviderPaymentId ?? $"SIM-{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}");
            else
                payment.Fail(request.Body.FailureReason ?? "Payment failed (simulated)");

            await _uow.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }
    }
}
