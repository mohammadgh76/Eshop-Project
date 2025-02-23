using Common.Query;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructure.Persistent.EF;
using Shop.Query.Category.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Query.Category.GetById
{
    public class GetCategoryByIdQuery : IBaseQuery<CetegoryDTO> 
    {
        public long CategoryId { get; set; }
    }

    public class GetCategoryByIdQueryHandler : IBaseQueryHandler<GetCategoryByIdQuery, CetegoryDTO>
    {
        private readonly ShopContext shopContext;

        public GetCategoryByIdQueryHandler(ShopContext shopContext)
        {
            this.shopContext = shopContext;
        }

        public async Task<CetegoryDTO> Handle(GetCategoryByIdQuery request, CancellationToken cancellationToken)
        {
            var catogory = await shopContext.Categories
                                            .FirstOrDefaultAsync(a=> a.Id == request.CategoryId);
            return catogory.MapCategory();
            
        }
    }
}
