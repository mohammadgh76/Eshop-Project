using Common.Query;
using Common.Query.Filters;
using Shop.Domain.SellerAgg;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Query.Seller.DTOs
{
    public class SellerDTO : BaseDTO
    {
        public long UserId { get;  set; }
        public string ShopName { get;  set; }
        public string NationalCode { get;  set; }
        public SellerStatus Status { get;  set; }
    }

    public class SellerFilterParams : BaseFilterParam
    {
        public string ShopName { get; set; }
        public string NationalCode { get; set; }
    }

    public class SellerFilterResult : BaseFilter<SellerDTO, SellerFilterParams>
    {

    }

}
