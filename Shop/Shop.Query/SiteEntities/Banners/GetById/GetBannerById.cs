using Common.Query;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructure.Persistent.EF;
using Shop.Query.SiteEntities.Banners.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Query.SiteEntities.Banners.GetById
{
    public class GetBannerById : IBaseQuery<BannerDTO>
    {
        public long BannerId { get; set; }

        public GetBannerById(long bannerId)
        {
            BannerId = bannerId;
        }
    }

    public class GetBannerByIdHandler : IBaseQueryHandler<GetBannerById, BannerDTO>
    {
        private readonly ShopContext shopContext;

        public GetBannerByIdHandler(ShopContext shopContext)
        {
            this.shopContext = shopContext;
        }

        public async Task<BannerDTO> Handle(GetBannerById request, CancellationToken cancellationToken)
        {
           var banner = await shopContext.Banners.FirstOrDefaultAsync(a=> a.Id == request.BannerId, cancellationToken);

            if (banner == null)
            {
                return null;
            }

            var model = new BannerDTO()
            {
                Id = request.BannerId,
                DateTime = banner.CreationDate,
                ImageName = banner.ImageName,
                Link = banner.Link,
                possition = banner.possition,

            };

            return model;
        }
    }
}
