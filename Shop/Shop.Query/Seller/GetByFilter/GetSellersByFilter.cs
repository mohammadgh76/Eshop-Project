using Common.Query.Filters;
using Shop.Query.Seller.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Query.Seller.GetByFilter
{
    public class GetSellersByFilter : QueryFilter<SellerFilterResult, SellerFilterParams>
    {
        public GetSellersByFilter(SellerFilterParams Filterparam) : base(Filterparam)
        {
        }
    }
}
