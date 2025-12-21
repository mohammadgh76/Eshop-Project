using Common.Application.Validation.FluentValidations;
using FluentValidation;

namespace Shop.Application.Product.AddImage
{
    public class AddProductImageCommandValidator: AbstractValidator<AddProductImageCommand>
    {
        public AddProductImageCommandValidator()
        {
            RuleFor(role => role.ImageName).NotNull().NotEmpty().JustImageFile();

            RuleFor(role=> role.Sequence).GreaterThanOrEqualTo(0).NotEmpty().NotEmpty();
        }
    }

}
