using Common.Application;
using FluentValidation;

namespace Shop.Application.Seller.AddInventory
{
    public class AddInventoryCommandValidator : AbstractValidator<AddInventoryCommand>
    {
        public AddInventoryCommandValidator()
        {
            RuleFor(role => role.Count)
                .NotNull()
                .NotEmpty()
                .GreaterThanOrEqualTo(1)
                .WithMessage(ValidationMessages.required("Count"));

            RuleFor(role => role.Price)
                .NotNull()
                .NotEmpty()
                .GreaterThanOrEqualTo(1000)
                .WithMessage(ValidationMessages.required("price"));

            RuleFor(role => role.DiscountPercent)
                .NotNull()
                .NotEmpty()
                .GreaterThanOrEqualTo(1)
                .WithMessage(ValidationMessages.required("discountpercent"));
        }
    }
}
