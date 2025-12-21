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
        //public CreateSliderCommand(string link, IFormFile imagefile, string tilte)
        //{
        //    Link = link;
        //    ImageFile = imagefile;
        //    Tilte = tilte;
        //}
        //public CreateSliderCommand()
        //{
            
        //}
        public string Title { get;  set; }
        public IFormFile ImageFile { get; set; }
        public string Link { get;  set; }
        
    }

}
