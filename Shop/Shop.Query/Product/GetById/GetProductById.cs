using Common.Query;
using Shop.Query.Product.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Query.Product.GetById
{
    public class GetProductById : IBaseQuery<ProductDto>
    {
        public long ProductId { get; set; }

        public GetProductById(long productId)
        {
            ProductId = productId;
        }
    }
}
