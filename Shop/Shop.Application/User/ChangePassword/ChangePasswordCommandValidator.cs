using Common.Application;
using FluentValidation;

namespace Shop.Application.User.ChangePassword
{
    public class ChangePasswordCommandValidator : AbstractValidator<ChangePasswordCommand> 
    {
        public ChangePasswordCommandValidator()
        {
            RuleFor(r => r.Password)
                .NotEmpty().WithMessage(ValidationMessages.required("کلمه عبور فعلی"))
                .MinimumLength(5).WithMessage(ValidationMessages.required("کلمه عبور فعلی"));

            RuleFor(r => r.CurrentPassword)
                .NotEmpty().WithMessage(ValidationMessages.required("کلمه عبور فعلی"))
                .MinimumLength(5).WithMessage(ValidationMessages.required("کلمه عبور فعلی"));
        }
    }

}
