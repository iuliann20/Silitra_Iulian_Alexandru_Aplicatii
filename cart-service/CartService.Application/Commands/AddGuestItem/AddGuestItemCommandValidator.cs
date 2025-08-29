using FluentValidation;

namespace CartService.Application.Commands.AddGuestItem
{
    public sealed class AddGuestItemCommandValidator : AbstractValidator<AddGuestItemCommand>
    {
        public AddGuestItemCommandValidator()
        {
            RuleFor(x => x.GuestKey).NotEmpty().MaximumLength(100);
            RuleFor(x => x.ProductId).NotEmpty();
            RuleFor(x => x.Quantity).GreaterThan(0).LessThanOrEqualTo(100);
        }
    }
}
