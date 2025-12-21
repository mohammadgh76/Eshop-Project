using Shop.Domain.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Domain.CommentAgg.CommentRepo
{
    public interface ICommentRepository : IBaseRepository<Comment>
    {
        Task DeleteComment(Comment comment);    
    }
}
