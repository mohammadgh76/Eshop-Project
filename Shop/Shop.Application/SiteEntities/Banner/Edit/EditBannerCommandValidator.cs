using Common.Application;
using Common.Application.Validation.FluentValidations;
using FluentValidation;

namespace Shop.Application.SiteEntities.Banner.Edit
{
    public class EditBannerCommandValidator : AbstractValidator<EditBannerCommand>
    {
        public EditBannerCommandValidator()
        {
            RuleFor(r => r.ImageFile)
                .NotNull()
                .WithMessage(ValidationMessages.required("Image"))
                .JustImageFile();

            RuleFor(r => r.Link)
                .NotNull()
                .NotEmpty()
                .WithMessage(ValidationMessages.required("Link"));

        }
    }

}
