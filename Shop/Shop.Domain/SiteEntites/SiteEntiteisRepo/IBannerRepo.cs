using Shop.Domain.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Domain.SiteEntites.SiteEntiteisRepo
{
    public interface IBannerRepo : IBaseRepository<Banner>
    {
        Task Delete(Banner banner);
    }
}
