using Common.Application;
using Microsoft.AspNetCore.Http;
using Shop.Domain.SiteEntites;

namespace Shop.Application.SiteEntities.Slider.Edit

{
    public class EditSliderCommand : IBaseCommand
    {

        public long Id { get; set; }
        public string Link { get; set; }
        public IFormFile? ImageFile { get; set; }
        public string Title { get; set; }
    }

}
