using PaymentService.Application.Abstractions.Messaging;
using PaymentService.Domain.Contracts.Response;
using PaymentService.Domain.Repositories;
using PaymentService.Domain.Shared;

namespace PaymentService.Application.Queries.GetPaymentByOrderId
{
    public sealed class GetPaymentByOrderIdQueryHandler : IQueryHandler<GetPaymentByOrderIdQuery, PaymentDto>
    {
        private readonly IPaymentRepository _payments;
        public GetPaymentByOrderIdQueryHandler(IPaymentRepository payments) => _payments = payments;


        public async Task<Result<PaymentDto>> Handle(GetPaymentByOrderIdQuery request, CancellationToken cancellationToken)
        {
            var payment = await _payments.GetByOrderIdAsync(request.OrderId, cancellationToken) ?? throw new InvalidOperationException("Payment not found.");

            return Result.Create(new PaymentDto
            {
                Id = payment.Id,
                Reference = payment.Reference,
                OrderId = payment.OrderId,
                UserId = payment.UserId,
                Amount = payment.Amount,
                Currency = payment.Currency,
                Status = payment.Status,
                ProviderPaymentId = payment.ProviderPaymentId,
                FailureReason = payment.FailureReason,
                CreatedAtUtc = payment.CreatedAtUtc
            });
        }
    }
}
