using Common.Query;
using Shop.Query.Comment.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Query.Comment.GetById
{
    public record GetCommentByIdQuery(long CommentId) : IBaseQuery<CommentDTO>;
}
