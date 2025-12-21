using Common.Application;
using Shop.Domain.CommentAgg.CommentRepo;

namespace Shop.Application.Comment.Delete
{
    public class DeleteCommentCommandHandler : IBaseCommandHandler<DeleteCommentCommand>
    {
        private readonly ICommentRepository commentRepository;

        public DeleteCommentCommandHandler(ICommentRepository commentRepository)
        {
            this.commentRepository = commentRepository;
        }

        public async Task<OperationResult> Handle(DeleteCommentCommand request, CancellationToken cancellationToken)
        {
            var comment = await commentRepository.GetTracking(request.CommentId);
            if (comment == null)
            {
                return OperationResult.NotFound();
            }

            await commentRepository.DeleteComment(comment);
            await commentRepository.Save();
            return OperationResult.Success();

        }
    }
}
