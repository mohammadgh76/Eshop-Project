using Common.Query;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructure.Persistent.EF;
using Shop.Query.Product.DTOs;

namespace Shop.Query.Product.GetById
{
    public class GetProductByIdHandler : IBaseQueryHandler<GetProductById, ProductDto>
    {
        private readonly ShopContext shopContext;

        public GetProductByIdHandler(ShopContext shopContext)
        {
            this.shopContext = shopContext;
        }

        public async Task<ProductDto> Handle(GetProductById request, CancellationToken cancellationToken)
        {
            var product = await shopContext.Products.FirstOrDefaultAsync(a=> a.Id == request.ProductId);
            if (product == null)
            {
                return null;
            }

            var model =  product.Map();
            model.SetCategoriesIDs(shopContext);
            return model;
        }
    }
}
