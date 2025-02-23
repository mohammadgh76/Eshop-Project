using Common.Query;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructure.Persistent.EF;
using Shop.Query.Category.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Query.Category.GetList
{
    public class GetCategoryListQuery : IBaseQuery<List<CetegoryDTO>>
    {

    }

    public class GetCategoryListQueryHandler : IBaseQueryHandler<GetCategoryListQuery, List<CetegoryDTO>>
    {
        private readonly ShopContext shopContext;

        public GetCategoryListQueryHandler(ShopContext shopContext)
        {
            this.shopContext = shopContext;
        }

        public async Task<List<CetegoryDTO>> Handle(GetCategoryListQuery request, CancellationToken cancellationToken)
        {
            var listOfCategories = await shopContext.Categories.ToListAsync();

           return listOfCategories.MapCategoryToDTOList();
        }
    }
}
