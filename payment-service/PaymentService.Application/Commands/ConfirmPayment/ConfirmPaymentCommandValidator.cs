using FluentValidation;

namespace PaymentService.Application.Commands.ConfirmPayment
{
    public sealed class ConfirmPaymentCommandValidator : AbstractValidator<ConfirmPaymentCommand>
    {
        public ConfirmPaymentCommandValidator()
        {
            RuleFor(x => x.OrderId).NotEmpty();
        }
    }
}
