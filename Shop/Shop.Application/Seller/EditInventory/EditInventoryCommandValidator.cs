using Common.Application;
using FluentValidation;

namespace Shop.Application.Seller.EditInventory
{
    public class EditInventoryCommandValidator : AbstractValidator<EditInventoryCommand>
    {
        public EditInventoryCommandValidator()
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
