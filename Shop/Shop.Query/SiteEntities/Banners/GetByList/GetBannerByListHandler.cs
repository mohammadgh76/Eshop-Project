using Common.Query;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructure.Persistent.EF;
using Shop.Query.SiteEntities.Banners.DTOs;

namespace Shop.Query.SiteEntities.Banners.GetByLis
{
    public class GetBannerByListHandler : IBaseQueryHandler<GetSliderByList, List<BannerDTO>>
    {
        private readonly ShopContext shopContext;

        public GetBannerByListHandler(ShopContext shopContext)
        {
            this.shopContext = shopContext;
        }

        public  async Task<List<BannerDTO>> Handle(GetSliderByList request, CancellationToken cancellationToken)
        {
          return await shopContext.Banners.Select(s=> new BannerDTO()
            {
                Id = s.Id,
                 DateTime = s.CreationDate,
                  ImageName = s.ImageName,
                   Link = s.Link,
                    possition = s.possition,
            }).ToListAsync(cancellationToken);   
        }
    }
}
