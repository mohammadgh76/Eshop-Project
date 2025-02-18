using FluentValidation;

namespace Shop.Application.Comment.ChangStatus
{
    public class ChangStatusCommentCommandValidator : AbstractValidator<ChangStatusCommentCommand>
    {
        public ChangStatusCommentCommandValidator()
        {
            RuleFor(r=> r.ChangStatus).NotEmpty().NotNull();
        }
    }
}
