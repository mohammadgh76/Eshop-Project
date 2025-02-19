using Common.Application;
using Microsoft.AspNetCore.Http;
using Shop.Domain.SiteEntites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Application.SiteEntities.Slider.Create
{
    public class CreateSliderCommand: IBaseCommand
    {
        public CreateSliderCommand(string link, IFormFile imagefile, string tilte)
        {
            Link = link;
            ImageFile = imagefile;
            Tilte = tilte;
        }

        public string Link { get; private set; }
        public IFormFile ImageFile { get; private set; }
        public string Tilte { get; private set; }
    }

}
