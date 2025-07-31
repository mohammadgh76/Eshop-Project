using Common.Application;
using FluentValidation;
using Common.Application.Validation.FluentValidations;

namespace Shop.Application.User.Edit
{
    public class EditUSerCommandValidator : AbstractValidator<EditUserCommand>
    {
        public EditUSerCommandValidator()
        {
            RuleFor(r => r.PhoneNumber)
                .NotNull()
                .NotEmpty()
                .ValidatePhonNumber();

            RuleFor(r => r.Email)
                .NotNull()
                .NotEmpty()
                .WithMessage(ValidationMessages.required("email"));


            //RuleFor(r => r.Password)
            //    .NotNull()
            //    .NotEmpty()
            //    .MinimumLength(8)
            //    .WithMessage(ValidationMessages.required("password"));


            RuleFor(r => r.Gender)
                .NotNull()
                .NotEmpty()
                .WithMessage(ValidationMessages.required("gender"));

            RuleFor(r => r.Avatar)
                .NotNull()
                .NotEmpty()
                .WithMessage(ValidationMessages.required("avatar"));
        }
    }
}
