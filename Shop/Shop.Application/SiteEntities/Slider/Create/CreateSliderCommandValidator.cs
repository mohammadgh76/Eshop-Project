using Common.Application;
using Common.Application.Validation.FluentValidations;
using FluentValidation;

namespace Shop.Application.SiteEntities.Slider.Create
{
    public class CreateSliderCommandValidator : AbstractValidator<CreateSliderCommand> 
    {
        public CreateSliderCommandValidator()
        {
            RuleFor(r => r.ImageFile)
                .JustImageFile();

            RuleFor(r => r.Link)
                .NotNull()
                .NotEmpty()
                .WithMessage(ValidationMessages.required("Link"));

            RuleFor(r => r.Title)
                .NotNull()
                .NotEmpty()
                .WithMessage(ValidationMessages.required("tilte"));
        }
    }

}
