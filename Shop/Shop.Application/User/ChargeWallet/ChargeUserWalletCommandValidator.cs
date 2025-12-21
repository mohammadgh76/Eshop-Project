using Common.Application;
using FluentValidation;

namespace Shop.Application.User.ChargeWallet
{
    public class ChargeUserWalletCommandValidator : AbstractValidator<ChargeUserWalletCommand>
    {
        public ChargeUserWalletCommandValidator()
        {
            RuleFor(r => r.Desciption)
                .NotNull()
                .NotEmpty();

            RuleFor(r => r.Price)
                .NotNull()
                .NotEmpty()
                .GreaterThan(1000)
                .WithMessage(ValidationMessages.required("email"));
        }
    }

}
