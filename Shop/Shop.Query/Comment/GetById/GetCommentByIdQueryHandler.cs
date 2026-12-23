using Common.Domain.Exceptions;
using Common.Query;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructure.Persistent.EF;
using Shop.Query.Comment.DTOs;

namespace Shop.Query.Comment.GetById
{
    public class GetCommentByIdQueryHandler : IBaseQueryHandler<GetCommentByIdQuery, CommentDTO>
    {
        private readonly ShopContext _context;

        public GetCommentByIdQueryHandler(ShopContext context)
        {
            _context = context;
        }

        public async Task<CommentDTO?> Handle(GetCommentByIdQuery request, CancellationToken cancellationToken)
        {
            var comment = await _context.Comments.FirstOrDefaultAsync(a=> a.Id == request.CommentId);

            if (comment == null)
            {
                throw new NullOrEmptyDomainDataException("کامنتی با این ای دی وجود نداره");
            }

            var res = comment.Map();
            return res;
        }
    }
}
