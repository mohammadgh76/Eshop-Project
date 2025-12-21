using Common.Application;
using FluentValidation;
using FluentValidation.Validators;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Application.Category.AddChild
{
    public class AddChildCategoryCommandValidator : AbstractValidator<AddChildCategoryCommand>  
    {
        public AddChildCategoryCommandValidator()
        {
            RuleFor(r => r.title)
            .NotEmpty()
            .NotNull()
            .WithMessage(ValidationMessages.required("عنوان"));

            RuleFor(r => r.slug)
            .NotEmpty()
            .NotNull()
            .WithMessage(ValidationMessages.required("اسلاگ"));

            RuleFor(r => r.ParentId)
            .NotEmpty()
            .NotNull();
        }
    }
}
