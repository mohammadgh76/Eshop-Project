using Shop.Query.Seller.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Query.Seller
{
    public static class SellerMapper
    {
        public static SellerDTO Map(this Domain.SellerAgg.Seller seller)
        {
            if (seller == null)
                return null;

            return new SellerDTO()
            {
                Id = seller.Id,
                DateTime = seller.CreationDate,
                Status = seller.Status,
                NationalCode = seller.NationalCode,
                ShopName = seller.ShopName,
                UserId = seller.UserId
            };
        }
    }
}
