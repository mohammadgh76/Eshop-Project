using Common.Query;
using Shop.Domain.ProductAgg.ProductRepo;
using Shop.Query.Product.DTOs;

namespace Shop.Query.Product.GetProductsQuery
{
    public class GetProductQueryHandler : IBaseQueryHandler<GetProductQuery, ProductDto>
    {
        private readonly IProductRepo productRepo;
        public GetProductQueryHandler(IProductRepo productRepo)
        {
            this.productRepo = productRepo;
        }
        public Task<ProductDto> Handle(GetProductQuery request, CancellationToken cancellationToken)
        {
            
        }
    }
}
