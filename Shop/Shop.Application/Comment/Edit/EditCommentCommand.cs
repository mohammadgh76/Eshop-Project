using Common.Application;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Application.Comment.Edit
{
    public record EditCommentCommand(long commentId, string text ,long UserId, long ProductId): IBaseCommand;
}
