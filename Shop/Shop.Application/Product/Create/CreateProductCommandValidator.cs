using Common.Application.Validation.FluentValidations;
using FluentValidation;

namespace Shop.Application.Product.Create
{
    internal class CreateProductCommandValidator: AbstractValidator<CreateProductCommand>
    {
        public CreateProductCommandValidator()
        {
            RuleFor(r => r.Title).NotNull().NotEmpty();
            RuleFor(r => r.Description).NotNull().NotEmpty();
            RuleFor(r => r.Slug).NotNull().NotEmpty();
            RuleFor(r=> r.ImageFile).NotEmpty().JustImageFile();

        }
    }
}
