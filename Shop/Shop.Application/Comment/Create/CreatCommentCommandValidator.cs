using Common.Application;
using FluentValidation;

namespace Shop.Application.Comment.Create
{
    public class CreatCommentCommandValidator : AbstractValidator<CreatCommentCommand>
    {
        public CreatCommentCommandValidator() 
        {
            RuleFor(r=> r.text).NotEmpty().MinimumLength(10).WithMessage(ValidationMessages.minLength("متن",10));
            RuleFor(r => r.ProductId).NotNull().NotEmpty();
        }
    }
}
