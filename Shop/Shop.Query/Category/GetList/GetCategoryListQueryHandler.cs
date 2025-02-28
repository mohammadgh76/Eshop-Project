using Common.Query;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructure.Persistent.EF;
using Shop.Query.Category.DTOs;

namespace Shop.Query.Category.GetList
{
    public class GetCategoryListQueryHandler : IBaseQueryHandler<GetCategoryListQuery, List<CetegoryDTO>>
    {
        private readonly ShopContext _shopContext;

        public GetCategoryListQueryHandler(ShopContext shopContext)
        {
            _shopContext = shopContext;
        }

        public  async Task<List<CetegoryDTO>> Handle(GetCategoryListQuery request, CancellationToken cancellationToken)
        {
            var listOfCategories = await _shopContext.Categories
                                                    .Where(r => r.ParentId == null)
                                                    .Include(c => c.CategoryChild)
                                                    .ThenInclude(c => c.CategoryChild)
                                                    .OrderByDescending(d => d.Id).ToListAsync(cancellationToken);

            return listOfCategories.Map();
        }
    }
}
