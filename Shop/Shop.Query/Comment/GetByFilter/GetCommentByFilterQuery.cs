using Common.Query;
using Common.Query.Filters;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructure.Persistent.EF;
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

    public class GetCommentByFilterQueryHandler : IBaseQueryHandler<GetCommentByFilterQuery, CommentFilterResult>
    {
        private readonly ShopContext shopContext;

        public GetCommentByFilterQueryHandler(ShopContext shopContext)
        {
            this.shopContext = shopContext;
        }

        public async Task<CommentFilterResult> Handle(GetCommentByFilterQuery request, CancellationToken cancellationToken)
        {
            var @params = request.Filterparam;
            var result = shopContext.Comments.OrderBy(a => a.CreationDate).AsQueryable();

            if (@params.CommentStaus != null)
            {
              result = result.Where(a => a.Staus == @params.CommentStaus);
            }

            if (@params.UserId != null)
            {
                result = result.Where(a => a.UserId == @params.UserId);
            }

            if (@params.StartDate != null)
            {
                result = result.Where(a => a.CreationDate.Date >= @params.StartDate.Date);
            }

            if (@params.EndDate != null)
            {
                result = result.Where(a => a.CreationDate.Date <= @params.EndDate.Date);
            }


            var skip = (@params.PageId -1) * @params.Take;
            var model = new CommentFilterResult()
            {
                Data = await result.Skip(skip).Take(@params.Take).Select(a => a.Map()).ToListAsync(),
                FilterParam = request.Filterparam
            };

            model.GeneratePaging(result, @params.Take, @params.PageId);
            return model;
        }
    }
}
