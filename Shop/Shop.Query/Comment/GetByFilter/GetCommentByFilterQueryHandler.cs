using Common.Query;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructure.Persistent.EF;
using Shop.Query.Comment.DTOs;

namespace Shop.Query.Comment.GetByFilter
{
    public class GetCommentByFilterQueryHandler : IBaseQueryHandler<GetCommentByFilterQuery, CommentFilterResult>
    {
        private GetCommentByFilterQueryHandler()
        {
            
        }
        private readonly ShopContext shopContext;

        public GetCommentByFilterQueryHandler(ShopContext shopContext)
        {
            this.shopContext = shopContext;
        }

        public async Task<CommentFilterResult> Handle(GetCommentByFilterQuery request, CancellationToken cancellationToken)
        {

            var @params = request.Filterparam;
            var result = shopContext.Comments.OrderBy(a=> a.CreationDate).AsQueryable();
  
            if (@params.CommentStaus != null)
            {
              result = result.Where(a => a.Staus == @params.CommentStaus);
            }

            if (@params.UserId != null)
            {
                result = result.Where(a => a.UserId == @params.UserId);
            }

            //if (@params.StartDate.Date != null)
            //{
            //    result = result.Where(a => a.CreationDate.Date <= @params.StartDate.Date);
            //}

            //if (@params.EndDate.Date != null)
            //{
            //    result = result.Where(a => a.CreationDate.Date >= @params.EndDate.Date);
            //}

            if (@params.ProductId != null)
            {
                //long productIdAsLong = (long)@params.ProductId;
                result = result.Where(r => r.ProductId == @params.ProductId);
            }




            var skip = (@params.PageId -1) * @params.Take;
            var model = new CommentFilterResult()
            {
                Data = await result.Skip(skip).Take(@params.Take).Select(a => a.MapFilterComment()).ToListAsync(),
                FilterParam = request.Filterparam
            };

            model.GeneratePaging(result, @params.Take, @params.PageId);
            return model;
        }
    }
}
