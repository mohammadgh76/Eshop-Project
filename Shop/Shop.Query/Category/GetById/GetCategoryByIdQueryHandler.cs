using Common.Query;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructure.Persistent.EF;
using Shop.Query.Category.DTOs;

namespace Shop.Query.Category.GetById
{
    public class GetCategoryByIdQueryHandler : IBaseQueryHandler<GetCategoryByIdQuery, CetegoryDTO>
    {
        private readonly ShopContext shopContext;

        public GetCategoryByIdQueryHandler(ShopContext shopContext)
        {
            this.shopContext = shopContext;
        }

        public async Task<CetegoryDTO> Handle(GetCategoryByIdQuery request, CancellationToken cancellationToken)
        {
            var catogory = await shopContext.Categories.Include(a=> a.CategoryChild)
                                            .FirstOrDefaultAsync(a=> a.Id == request.CategoryId);
            return  catogory.Map();
            
        }
    }
}
