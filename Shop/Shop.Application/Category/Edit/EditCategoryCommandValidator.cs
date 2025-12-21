using Common.Application;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Application.Category.Edit
{
    public class EditCategoryCommandValidator : AbstractValidator<EditCategoryCommand>
    {
        public EditCategoryCommandValidator()
        {
            RuleFor(r => r.title)
            .NotEmpty()
            .NotNull()
            .WithMessage(ValidationMessages.required("عنوان"));

            RuleFor(r => r.slug)
            .NotEmpty()
            .NotNull()
            .WithMessage(ValidationMessages.required("اسلاگ"));

            RuleFor(r => r.Id)
            .NotEmpty()
            .NotNull();            
        }
    }
}
