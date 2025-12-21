using Common.Application;
using Common.Application.Validation.FluentValidations;
using FluentValidation;

namespace Shop.Application.User.AddAddress
{
    public class AddAddressCommandValdator :AbstractValidator<AddAddressCommand> 
    {
        public AddAddressCommandValdator()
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


            RuleFor(r => r.Shire)
                .NotNull()
                .NotEmpty()
                .WithMessage(ValidationMessages.required("Shire"));


            RuleFor(r => r.City)
                .NotNull()
                .NotEmpty()
                .MinimumLength(8)
                .WithMessage(ValidationMessages.required("City"));


            RuleFor(r => r.PostalAddress)
                .NotNull()
                .NotEmpty()
                .WithMessage(ValidationMessages.required("PostalAddress"));

            RuleFor(r => r.PostalCode)
                .NotNull()
                .NotEmpty()
                .Length(10)
                .WithMessage(ValidationMessages.required("PostalCode"));

            RuleFor(r => r.NationalCode)
                .NotNull()
                .NotEmpty()
                .WithMessage(ValidationMessages.required("NationalCode"))
                .ValidatNationalCode();
        }
    }


}
