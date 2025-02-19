using Common.Application;
using Microsoft.AspNetCore.Http;
using Shop.Domain.SiteEntites;

namespace Shop.Application.SiteEntities.Banner.Edit
{
    public class EditBannerCommand : IBaseCommand
    {
        public EditBannerCommand(long bannerId, string link, IFormFile imageFile, Possition possition)
        {
            BannerId = bannerId;
            Link = link;
            ImageFile = imageFile;
            this.possition = possition;
        }

        public long BannerId { get; set; }
        public string Link { get; private set; }
        public IFormFile ImageFile { get; private set; }
        public Possition possition { get; private set; }
    }

}
