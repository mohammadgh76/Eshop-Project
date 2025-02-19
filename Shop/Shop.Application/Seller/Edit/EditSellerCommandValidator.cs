using Common.Application;
using Common.Application.Validation.FluentValidations;
using FluentValidation;

namespace Shop.Application.Seller.Edit
{
    public class EditSellerCommandValidator : AbstractValidator<EditSellerCommand>
    {
        public EditSellerCommandValidator()
        {
            RuleFor(role => role.ShopName)
                .NotEmpty()
                .NotNull()
                .WithMessage(ValidationMessages.required("عنوان"));

            RuleFor(role => role.NationalCode)
                .NotEmpty()
                .NotNull()
                .WithMessage(ValidationMessages.required("کد ملی"))
                .ValidatNationalCode();
        }
    }
}
