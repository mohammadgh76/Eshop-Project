using Common.Application.Validation.FluentValidations;
using FluentValidation;

namespace Shop.Application.Product.Edit
{
    public class EditProductCommandValidator : AbstractValidator<EditProductCommand>
    {
        public EditProductCommandValidator() 
        {
            RuleFor(r => r.Title).NotNull().NotEmpty();
            RuleFor(r => r.Description).NotNull().NotEmpty();
            RuleFor(r => r.Slug).NotNull().NotEmpty();
            RuleFor(r => r.ImageFile).NotEmpty().WithMessage("Image Name Can not be null").JustImageFile();
        }
    }
}
