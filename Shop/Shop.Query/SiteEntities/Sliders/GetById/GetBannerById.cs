using Common.Query;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructure.Persistent.EF;
using Shop.Query.SiteEntities.Banners.DTOs;
using Shop.Query.SiteEntities.Sliders.DTos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Query.SiteEntities.Sliders.GetById
{
    public class GetSliderById : IBaseQuery<SliderDTO>
    {
        public long SliderId { get; set; }

        public GetSliderById(long sliderId)
        {
            SliderId = sliderId;
        }
    }

    public class GetSliderByIdHandler : IBaseQueryHandler<GetSliderById, SliderDTO>
    {
        private readonly ShopContext shopContext;

        public GetSliderByIdHandler(ShopContext shopContext)
        {
            this.shopContext = shopContext;
        }

        public async Task<SliderDTO> Handle(GetSliderById request, CancellationToken cancellationToken)
        {
            var slider = await shopContext.Sliders.FirstOrDefaultAsync(a => a.Id == request.SliderId, cancellationToken);

            if (slider == null)
            {
                return null;
            }

            var model = new SliderDTO()
            {
                Id = slider.Id,
                DateTime = slider.CreationDate,
                ImageName = slider.ImageName,
                Link = slider.Link,
                Title = slider.Title,

            };

            return model;
        }
    }
}
