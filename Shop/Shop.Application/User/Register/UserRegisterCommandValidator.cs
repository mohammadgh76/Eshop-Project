using Common.Application;
using Common.Application.Validation.FluentValidations;
using FluentValidation;

namespace Shop.Application.User.Register
{
    public class UserRegisterCommandValidator : AbstractValidator<UserRegisterCommand>
    {
        public UserRegisterCommandValidator()
        {
            RuleFor(r => r.phonnumber)
                .NotNull()
                .NotEmpty()
                .ValidatePhonNumber();

            RuleFor(r => r.email)
                .NotNull()
                .NotEmpty()
                .WithMessage(ValidationMessages.required("email"));

            RuleFor(r => r.password)
                .NotNull()
                .NotEmpty()
                .MinimumLength(8)
                .WithMessage(ValidationMessages.required("password"));

        }
    }
}
