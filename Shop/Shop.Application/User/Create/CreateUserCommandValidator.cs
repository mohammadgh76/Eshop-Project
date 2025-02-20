using Common.Application;
using FluentValidation;
using Common.Application.Validation.FluentValidations;

namespace Shop.Application.User.Create
{
    public class CreateUserCommandValidator : AbstractValidator<CreateUserCommand> 
    {
        public CreateUserCommandValidator()
        {
            RuleFor(r => r.PhoneNumber)
                .NotNull()
                .NotEmpty()
                .ValidatePhonNumber();


            RuleFor(r => r.Name)
                .NotNull()
                .NotEmpty()
                .WithMessage(ValidationMessages.required("name"));

            RuleFor(r => r.Family)
                .NotNull()
                .NotEmpty()
                .WithMessage(ValidationMessages.required("family"));


            RuleFor(r => r.Email)
                .NotNull()
                .NotEmpty()
                .WithMessage(ValidationMessages.required("email"));


            RuleFor(r => r.Password)
                .NotNull()
                .NotEmpty()
                .MinimumLength(8)
                .WithMessage(ValidationMessages.required("password"));


            RuleFor(r => r.Gender)
                .NotNull()
                .NotEmpty()
                .WithMessage(ValidationMessages.required("gender"));
                

        }
    }


}
