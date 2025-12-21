using Common.Query;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructure.Persistent.EF;
using Shop.Query.Category.DTOs;

namespace Shop.Query.Category.GetByParentId
{
    public class GetCategotyByParentIdHandler : IBaseQueryHandler<GetCategotyByParentId, List<SubCetegoryDTO>>
    {
        private readonly ShopContext shopContext;

        public GetCategotyByParentIdHandler(ShopContext shopContext)
        {
            this.shopContext = shopContext;
        }

        public async Task<List<SubCetegoryDTO>> Handle(GetCategotyByParentId request, CancellationToken cancellationToken)
        {
            var res = await shopContext.Categories.Where(c => c.ParentId == request.ParentId).ToListAsync(cancellationToken);
            return res.MapChildren();
        }
    }
}
