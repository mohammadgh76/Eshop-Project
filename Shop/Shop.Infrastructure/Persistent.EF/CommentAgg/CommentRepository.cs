using Shop.Domain.CommentAgg;
using Shop.Domain.CommentAgg.CommentRepo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Infrastructure.Persistent.EF.CommentAgg
{
    public class CommentRepository : BaseRepository<Comment>, ICommentRepository
    {
        public CommentRepository(ShopContext context) : base(context)
        {
        }

        public async Task DeleteComment(Comment comment)
        {
            Context.Comments.Remove(comment);
        }
    }
}
