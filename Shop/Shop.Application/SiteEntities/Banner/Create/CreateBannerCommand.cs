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
        public CreateBannerCommand(string link, IFormFile imagefile, Possition possition)
        {
            Link = link;
            ImageFile = imagefile;
            this.possition = possition;
        }

        public string Link { get; private set; }
        public IFormFile ImageFile { get; private set; }
        public Possition possition { get; private set; }
    }

}
