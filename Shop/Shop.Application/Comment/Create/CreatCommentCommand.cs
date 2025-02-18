using Common.Application;
using Shop.Application.Category.Edit;
using Shop.Domain.CommentAgg;
using System;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Application.Comment.Create
{
    public record CreatCommentCommand(string text, long UserId, long ProductId) : IBaseCommand;
}
