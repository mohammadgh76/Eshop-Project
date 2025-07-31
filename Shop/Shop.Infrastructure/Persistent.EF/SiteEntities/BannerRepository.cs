using Shop.Domain.SiteEntites;
using Shop.Domain.SiteEntites.SiteEntiteisRepo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Infrastructure.Persistent.EF.SiteEntities
{
    public class BannerRepository : BaseRepository<Banner>, IBannerRepo
    {
        public BannerRepository(ShopContext context) : base(context)
        {
        }

        public async Task Delete(Banner banner)
        {
           Context.Banners.Remove(banner);
        }
    }
}
