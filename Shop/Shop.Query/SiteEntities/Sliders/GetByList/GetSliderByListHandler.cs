using Common.Query;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructure.Persistent.EF;
using Shop.Query.SiteEntities.Banners.DTOs;
using Shop.Query.SiteEntities.Sliders.DTos;

namespace Shop.Query.SiteEntities.Sliders.GetByLis
{
    public class GetSliderByListHandler : IBaseQueryHandler<GetSliderByList, List<SliderDTO>>
    {
        private readonly ShopContext shopContext;

        public GetSliderByListHandler(ShopContext shopContext)
        {
            this.shopContext = shopContext;
        }

        public  async Task<List<SliderDTO>> Handle(GetSliderByList request, CancellationToken cancellationToken)
        {
          return await shopContext.Sliders.Select(s=> new SliderDTO()
            {
                Id = s.Id,
                 DateTime = s.CreationDate,
                  ImageName = s.ImageName,
                   Link = s.Link,
                    Title = s.Title,
                    
            }).ToListAsync(cancellationToken);   
        }
    }
}
