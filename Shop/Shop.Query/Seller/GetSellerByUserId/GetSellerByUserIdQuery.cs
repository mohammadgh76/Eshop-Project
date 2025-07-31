using Common.Query;
using Shop.Query.Seller.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Query.Seller.GetSellerByUserId
{
    public class GetSellerByUserIdQuery : IBaseQuery<SellerDTO>
    {
        public long UserId { get; set; }

        public GetSellerByUserIdQuery(long userId)
        {
            UserId = userId;
        }
    }
}
