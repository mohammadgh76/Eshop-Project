using Common.Application;
using Common.Application.Validation.FluentValidations;
using FluentValidation;

namespace Shop.Application.Order.CheckOut
{
    public class OrderCheckOutCommandValidator: AbstractValidator<OrderCheckOutCommand>
    {
        public OrderCheckOutCommandValidator()
        {
            RuleFor(r => r.Name)
                .NotEmpty()
                .NotNull()
                .WithMessage(ValidationMessages.required("وارد کردن این فیلد الزامی است"));

            RuleFor(r => r.Family)
                .NotEmpty()
                .NotNull()
                .WithMessage(ValidationMessages.required("وارد کردن این فیلد الزامی است"));

            RuleFor(r => r.Shire)
                .NotEmpty()
                .NotNull()
                .WithMessage(ValidationMessages.required("وارد کردن این فیلد الزامی است"));

            RuleFor(r => r.City)
                .NotEmpty()
                .NotNull()
                .WithMessage(ValidationMessages.required("وارد کردن این فیلد الزامی است"));

            RuleFor(r => r.NationalCode)
                .NotEmpty()
                .NotNull()
                .MaximumLength(10)
                .MinimumLength(10)
                .WithMessage(ValidationMessages.required("وارد کردن این فیلد الزامی است"))
                .ValidatNationalCode();

            RuleFor(r => r.PostalAddress)
                .NotEmpty()
                .NotNull()
                .WithMessage(ValidationMessages.required("وارد کردن این فیلد الزامی است"));

            RuleFor(r => r.PostalCode)
                .NotEmpty()
                .NotNull()
                .WithMessage(ValidationMessages.required("وارد کردن این فیلد الزامی است"));

            RuleFor(r => r.PhoneNumber)
               .NotEmpty()
               .NotNull()
               .MaximumLength(11)
               .MinimumLength(11)
               .WithMessage(ValidationMessages.required("وارد کردن این فیلد الزامی است"));
        }
    }
}
