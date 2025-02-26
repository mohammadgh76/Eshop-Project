using Common.Query;
using Shop.Query.Product.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Query.Product.GetBySlug
{
    public class GetProductBySlug : IBaseQuery<ProductDto>
    {
        public string Slug { get; set; }

        public GetProductBySlug(string slug)
        {
            Slug = slug;
        }
    }
}
