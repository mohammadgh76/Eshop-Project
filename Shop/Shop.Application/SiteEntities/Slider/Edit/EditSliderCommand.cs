using Common.Application;
using Microsoft.AspNetCore.Http;
using Shop.Domain.SiteEntites;

namespace Shop.Application.SiteEntities.Slider.Edit

{
    public class EditSliderCommand : IBaseCommand
    {
        public EditSliderCommand(long sliderrId, string link, IFormFile imageFile, string tilte)
        {
            SliderrId = sliderrId;
            Link = link;
            ImageFile = imageFile;
            Tilte = tilte;
        }

        public long SliderrId { get; set; }
        public string Link { get; private set; }
        public IFormFile ImageFile { get; private set; }
        public string Tilte { get; private set; }
    }

}
