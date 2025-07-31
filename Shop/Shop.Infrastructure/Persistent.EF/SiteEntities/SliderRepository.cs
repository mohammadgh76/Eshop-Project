using Shop.Domain.SiteEntites;
using Shop.Domain.SiteEntites.SiteEntiteisRepo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Infrastructure.Persistent.EF.SiteEntities
{
    public class SliderRepository : BaseRepository<Slider>, ISliderRepo
    {
        public SliderRepository(ShopContext context) : base(context)
        {
        }

        public void Delete(Slider slider)
        {
            Context.Sliders.Remove(slider);
            
        }
    }
}
