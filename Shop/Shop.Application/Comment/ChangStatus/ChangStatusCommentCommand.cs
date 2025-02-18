using Common.Application;
using Shop.Domain.CommentAgg;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Application.Comment.ChangStatus
{
    public record ChangStatusCommentCommand(long commentId, CommentStaus ChangStatus) : IBaseCommand;
}
