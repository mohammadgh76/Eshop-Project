using Common.Query;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructure.Persistent.EF;
using Shop.Query.Seller.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Query.Seller.GetById
{
    public class GetSellerById : IBaseQuery<SellerDTO>
    {
        public long SellerId { get; set; }

        public GetSellerById(long sellerId)
        {
            SellerId = sellerId;
        }
    }

    public class GetSellerByIdHandler : IBaseQueryHandler<GetSellerById, SellerDTO>
    {
        private readonly ShopContext shopContext;

        public GetSellerByIdHandler(ShopContext shopContext)
        {
            this.shopContext = shopContext;
        }

        public async Task<SellerDTO> Handle(GetSellerById request, CancellationToken cancellationToken)
        {
            var seller = await shopContext.Sellers.FirstOrDefaultAsync(s=> s.Id == request.SellerId);

            if (seller is null)
            {
                return new SellerDTO();
            }

            var model = new SellerDTO()
            {
                Id = request.SellerId,
                DateTime = seller.CreationDate,
                NationalCode = seller.NationalCode,
                ShopName = seller.ShopName,
                Status = seller.Status
            };

            return model;
        }
    }
}
