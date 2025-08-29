using FluentValidation;

namespace OrderService.Application.Commands.PlaceOrder
{
    public sealed class PlaceOrderCommandValidator : AbstractValidator<PlaceOrderCommand>
    {
        public PlaceOrderCommandValidator()
        {
            RuleFor(x => x.UserId).NotEmpty();
            RuleFor(x => x.Body.Items).NotEmpty();
            RuleForEach(x => x.Body.Items).ChildRules(item =>
            {
                item.RuleFor(i => i.ProductId).NotEmpty();
                item.RuleFor(i => i.Quantity).GreaterThan(0).LessThanOrEqualTo(100);
            });
            RuleFor(x => x.Body.Address.FullName).NotEmpty();
            RuleFor(x => x.Body.Address.Phone).NotEmpty();
            RuleFor(x => x.Body.Address.Line1).NotEmpty();
            RuleFor(x => x.Body.Address.City).NotEmpty();
            RuleFor(x => x.Body.Address.Region).NotEmpty();
            RuleFor(x => x.Body.Address.PostalCode).NotEmpty();
            RuleFor(x => x.Body.Address.Country).NotEmpty();
        }
    }
}
