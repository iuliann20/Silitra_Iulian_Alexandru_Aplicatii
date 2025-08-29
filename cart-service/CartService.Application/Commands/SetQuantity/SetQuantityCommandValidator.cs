using FluentValidation;

namespace CartService.Application.Commands.SetQuantity
{
    public sealed class SetQuantityCommandValidator : AbstractValidator<SetQuantityCommand>
    {
        public SetQuantityCommandValidator()
        {
            RuleFor(x => x.Quantity).GreaterThanOrEqualTo(0).LessThanOrEqualTo(100);
        }
    }
}
