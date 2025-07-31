using Common.Application;
using Microsoft.AspNetCore.Http;
using Shop.Domain.SiteEntites;

namespace Shop.Application.SiteEntities.Banner.Edit
{
    public class EditBannerCommand : IBaseCommand
    {
        public long Id { get; set; }
        public string Link { get;  set; }
        public IFormFile ImageFile { get;  set; }
        public Possition Possition { get;  set; }
    }

}
