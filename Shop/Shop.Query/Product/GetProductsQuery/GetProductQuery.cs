using Common.Query;
using Shop.Query.Product.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Query.Product.GetProductsQuery
{
    public class GetProductQuery : IBaseQuery<ProductDto>
    {
        public int ProductId { get; }

        public GetProductQuery(int productId)
        {
            ProductId = productId;
        }
    }
}
