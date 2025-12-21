using Common.Query.Filters;
using Shop.Query.Comment.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Query.Comment.GetByFilter
{
    public class GetCommentByFilterQuery : QueryFilter<CommentFilterResult, CommentFilterParam>
    {
        public GetCommentByFilterQuery(CommentFilterParam Filterparam) : base(Filterparam)
        {
        }
    }
}
