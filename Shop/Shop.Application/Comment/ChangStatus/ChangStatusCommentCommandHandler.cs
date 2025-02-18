using Common.Application;
using Shop.Domain.CommentAgg.CommentRepo;

namespace Shop.Application.Comment.ChangStatus
{
    public class ChangStatusCommentCommandHandler : IBaseCommandHandler<ChangStatusCommentCommand>
    {
        private readonly ICommentRepository commentRepository;

        public ChangStatusCommentCommandHandler(ICommentRepository commentRepository)
        {
            this.commentRepository = commentRepository;
        }
        public async Task<OperationResult> Handle(ChangStatusCommentCommand request, CancellationToken cancellationToken)
        {
            var comment = await commentRepository.GetTracking(request.commentId);
            if (comment == null)
            {
                return OperationResult.NotFound();
            }
            comment.ChangeStatus(request.ChangStatus);
            await commentRepository.Save();
            return OperationResult.Success();
        }
    }
}
