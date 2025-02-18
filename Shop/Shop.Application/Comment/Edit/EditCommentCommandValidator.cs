using Common.Application;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Application.Comment.Edit
{
    public class EditCommentCommandValidator : AbstractValidator<EditCommentCommand>
    {
        public EditCommentCommandValidator() 
        {
            RuleFor(r => r.text).NotEmpty().MinimumLength(10).WithMessage(ValidationMessages.minLength("متن", 10));
        }
    }
}
