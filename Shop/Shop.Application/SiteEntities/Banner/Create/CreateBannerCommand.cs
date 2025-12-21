using Common.Application;
using Microsoft.AspNetCore.Http;
using Shop.Domain.SiteEntites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Application.SiteEntities.Banner.Create
{
    public class CreateBannerCommand: IBaseCommand
    {
 
        public string Link { get;  set; }
        public IFormFile ImageFile { get;  set; }
        public Possition Possition { get;  set; }
    }

}
