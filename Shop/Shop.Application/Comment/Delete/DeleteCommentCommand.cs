using Common.Application;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Application.Comment.Delete
{
    public class DeleteCommentCommand : IBaseCommand
    {
        public long CommentId { get; set; }

        public DeleteCommentCommand(long commentId)
        {
            CommentId = commentId;
        }
    }
}
