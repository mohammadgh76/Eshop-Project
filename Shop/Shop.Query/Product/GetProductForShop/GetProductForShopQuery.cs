using Common.Query.Filters;
using Microsoft.EntityFrameworkCore;
using Shop.Query.Product.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Query.Product.GetProductForShop
{
    public class GetProductForShopQuery : QueryFilter<ProductShopResult, ProductShopDataParams>
    {
        public GetProductForShopQuery(ProductShopDataParams shopDataParams):base(shopDataParams)
        {
            
        }
    }
    
}
