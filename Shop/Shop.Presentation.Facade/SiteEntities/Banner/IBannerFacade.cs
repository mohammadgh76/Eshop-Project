using Common.Application;
using Shop.Application.SiteEntities.Banner.Create;
using Shop.Application.SiteEntities.Banner.Edit;
using Shop.Query.SiteEntities.Banners.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Presentation.Facade.SiteEntities.Banner
{
    public interface IBannerFacade
    {
        Task<OperationResult> Create(CreateBannerCommand command);
        Task<OperationResult> Edit(EditBannerCommand command);
        Task<OperationResult> DeleteBanner(long id);
        Task<BannerDTO> GetById(long id);
        Task<List<BannerDTO>> GetByList();


    }
}
