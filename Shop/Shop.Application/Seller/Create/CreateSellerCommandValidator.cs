using Common.Application;
using Common.Application.Validation.FluentValidations;
using FluentValidation;

namespace Shop.Application.Seller.Create
{
    public class CreateSellerCommandValidator : AbstractValidator<CreateSellerCommand>
    {
        public CreateSellerCommandValidator()
        {
            RuleFor(role=> role.ShopName)
                .NotEmpty()
                .NotNull()
                .WithMessage(ValidationMessages.required("عنوان"));

            RuleFor(role => role.NationalCode)
                .NotEmpty()
                .NotNull()
                .MaximumLength(10).MinimumLength(10)
                .WithMessage(ValidationMessages.required("کد ملی"));
                //.ValidatNationalCode();
        }
    }
}
