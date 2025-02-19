using Common.Application.Validation.FluentValidations;
using FluentValidation;

namespace Shop.Application.Product.AddImage
{
    public class AddOrderImageCommandValidator: AbstractValidator<AddOrderImageCommand>
    {
        public AddOrderImageCommandValidator()
        {
            RuleFor(role => role.ImageName).NotNull().NotEmpty().JustImageFile();

            RuleFor(role=> role.Sequence).GreaterThanOrEqualTo(0).NotEmpty().NotEmpty();
        }
    }

}
