using Common.Query;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructure.Persistent.EF;
using Shop.Query.Comment.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Query.Comment.GetById
{
    public record GetCommentByIdQuery(long CommentId) : IBaseQuery<CommentDTO>;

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
                return null;
            }

            var res = comment.Map();
            return res;
        }
    }
}
