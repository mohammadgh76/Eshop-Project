using Common.Application;
using Shop.Domain.CommentAgg.CommentRepo;

namespace Shop.Application.Comment.Create
{
    public class CreatCommentCommandHnadLer : IBaseCommandHandler<CreatCommentCommand>
    {
        private readonly ICommentRepository commentRepository;

        public CreatCommentCommandHnadLer(ICommentRepository commentRepository)
        {
            this.commentRepository = commentRepository;
        }

        public async Task<OperationResult> Handle(CreatCommentCommand request, CancellationToken cancellationToken)
        {
            var commnet = new Domain.CommentAgg.Comment(request.UserId, request.ProductId, request.text);
            await commentRepository.Add(commnet);
            await commentRepository.Save();
            return OperationResult.Success();
        }

    }
}
