using Common.AspNetCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Shop.Application.Role.Create;
using Shop.Application.Role.Edit;
using Shop.Application.SiteEntities.Banner.Create;
using Shop.Application.SiteEntities.Banner.Edit;
using Shop.Presentation.Facade.Role;
using Shop.Presentation.Facade.SiteEntities.Banner;
using Shop.Query.Role.DTOs;
using Shop.Query.SiteEntities.Banners.DTOs;

namespace Shop.Api.Controllers
{
    //[CustomPerrmissinChecker(Domain.RoleAgg.Enums.Permission.PanelAdmin)]
    public class BannerController : ApiController
    {
        private readonly IBannerFacade bannerFacade;

        public BannerController(IBannerFacade bannerFacade)
        {
            this.bannerFacade = bannerFacade;
        }
        [HttpPost("CreateBanner")]
        public async Task<ApiResult> CreateBanner([FromForm] CreateBannerCommand command)
        {
            var res = await bannerFacade.Create(command);
            return CommandResult(res);
        }

        [HttpPut("EditBanner")]
        public async Task<ApiResult> EditBanner([FromForm] EditBannerCommand command)
        {
            var res = await bannerFacade.Edit(command);
            return CommandResult(res);
        }
        //[Authorize]
        [HttpGet("{id}")]
        public async Task<ApiResult<BannerDTO>> GetBanner(long id)
        {
            var res = await bannerFacade.GetById(id);
            return QueryResult(res);
        }

        [HttpDelete("DeleteBanner{id}")]
        public async Task<ApiResult> DeleteBanner(long id)
        {
            var res = await bannerFacade.DeleteBanner(id);
            return CommandResult(res);
        }
        //[CustomPerrmissinChecker(Domain.RoleAgg.Enums.Permission.PanelAdmin)]
        [HttpGet("GetBannerLists")]
        public async Task<ApiResult<List<BannerDTO>>> GetBannerLists()
        {
            var res = await bannerFacade.GetByList();
            return QueryResult(res);
        }
    }
}
