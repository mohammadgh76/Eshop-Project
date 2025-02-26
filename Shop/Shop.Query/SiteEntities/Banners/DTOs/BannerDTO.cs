using Common.Query;
using Shop.Domain.SiteEntites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Query.SiteEntities.Banners.DTOs
{
    public class BannerDTO : BaseDTO
    {
        public string Link { get;  set; }
        public string ImageName { get;  set; }
        public Possition possition { get;  set; }
    }
}
