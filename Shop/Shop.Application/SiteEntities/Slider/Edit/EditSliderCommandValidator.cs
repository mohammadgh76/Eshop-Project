using Common.Application;
using Common.Application.Validation.FluentValidations;
using FluentValidation;

namespace Shop.Application.SiteEntities.Slider.Edit
{
    public class EditSliderCommandValidator : AbstractValidator<EditSliderCommand>
    {
        public EditSliderCommandValidator()
        {
            RuleFor(r => r.ImageFile)
                .NotNull()
                .WithMessage(ValidationMessages.required("Image"))
                .JustImageFile();

            RuleFor(r => r.Link)
                .NotNull()
                .NotEmpty()
                .WithMessage(ValidationMessages.required("Link"));

            RuleFor(r => r.Title)
                .NotNull()
                .NotEmpty()
                .WithMessage(ValidationMessages.required("Title"));

        }
    }

}
