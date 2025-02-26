using Common.Query;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructure.Persistent.EF;
using Shop.Query.Product.DTOs;

namespace Shop.Query.Product.GetBySlug
{
    public class GetProductBySlugHandler : IBaseQueryHandler<GetProductBySlug, ProductDto>
    {
        private readonly ShopContext shopContext;

        public GetProductBySlugHandler(ShopContext shopContext)
        {
            this.shopContext = shopContext;
        }

        public async Task<ProductDto> Handle(GetProductBySlug request, CancellationToken cancellationToken)
        {
            var product =await shopContext.Products.FirstOrDefaultAsync(a=> a.Slug == request.Slug);
            if (product == null)
            {
                return null;
            }

            var model = product.Map();
            model.SetCategoriesIDs(shopContext);
            
            return model;
        }
    }
}
