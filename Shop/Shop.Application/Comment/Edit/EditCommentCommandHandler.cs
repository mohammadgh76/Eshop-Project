using Common.Application;
using Shop.Domain.CommentAgg.CommentRepo;

namespace Shop.Application.Comment.Edit
{
    public class EditCommentCommandHandler : IBaseCommandHandler<EditCommentCommand>
    {

        private readonly ICommentRepository commentRepository;

        public EditCommentCommandHandler(ICommentRepository commentRepository)
        {
            this.commentRepository = commentRepository;
        }
        public async Task<OperationResult> Handle(EditCommentCommand request, CancellationToken cancellationToken)
        {
            var comment = await commentRepository.GetTracking(request.commentId);
            if (comment == null || (comment.UserId != request.UserId && comment.ProductId != request.ProductId))
            {
                return OperationResult.NotFound();
            }

            comment.EditComment(request.text);

            await commentRepository.Save();
            return OperationResult.Success();
        }
    }
}
