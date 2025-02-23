using Common.Query;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructure.Persistent.EF;
using Shop.Query.Category.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Query.Category.GetByParentId
{
    public class GetCategotyByParentId : IBaseQuery<List<SubCetegoryDTO>>
    {
        public long ParentId { get; set; }
    }

    public class GetCategotyByParentIdHandler : IBaseQueryHandler<GetCategotyByParentId, List<SubCetegoryDTO>>
    {
        private readonly ShopContext shopContext;
        public async Task<List<SubCetegoryDTO>> Handle(GetCategotyByParentId request, CancellationToken cancellationToken)
        {
            var res = await shopContext.Categories.Where(c => c.ParentId == request.ParentId).ToListAsync();
            return res.MapCategoryChilds();
        }
    }
}
