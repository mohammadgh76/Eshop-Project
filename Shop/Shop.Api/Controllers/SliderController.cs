using Common.AspNetCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Shop.Application.SiteEntities.Banner.Create;
using Shop.Application.SiteEntities.Banner.Edit;
using Shop.Application.SiteEntities.Slider.Create;
using Shop.Application.SiteEntities.Slider.Delete;
using Shop.Application.SiteEntities.Slider.Edit;
using Shop.Domain.SiteEntites.SiteEntiteisRepo;
using Shop.Presentation.Facade.SiteEntities.Banner;
using Shop.Presentation.Facade.SiteEntities.Slider;
using Shop.Query.SiteEntities.Banners.DTOs;
using Shop.Query.SiteEntities.Sliders.DTos;

namespace Shop.Api.Controllers
{
    //[CustomPerrmissinChecker(Domain.RoleAgg.Enums.Permission.PanelAdmin)]
    public class SliderController : ApiController
    {
        private readonly ISliderFacade sliderFacade;

        public SliderController(ISliderFacade sliderFacade)
        {
            this.sliderFacade = sliderFacade;
        }

        [HttpPost("CreateSlider")]
        public async Task<ApiResult> CreateSlider([FromForm] CreateSliderCommand command)
        {
            var res = await sliderFacade.Create(command);
            return CommandResult(res);
        }

        [HttpPut("EditSlider")]
        public async Task<ApiResult> EditSlider([FromForm] EditSliderCommand command)
        {
            var res = await sliderFacade.Edit(command);
            return CommandResult(res);
        }

        [HttpGet("{id}")]
        public async Task<ApiResult<SliderDTO>> GetRole(long id)
        {
            var res = await sliderFacade.GetById(id);
            return QueryResult(res);
        }

        [AllowAnonymous]
        [HttpGet("GetSliderLists")]
        public async Task<ApiResult<List<SliderDTO>>> GetSliderLists()
        {
            var res = await sliderFacade.GetByList();
            return QueryResult(res);
        }

        [HttpDelete("Delete{sliderId}")]
        public async Task<ApiResult> DeleteSlider(long sliderId)
        {
            var res = await sliderFacade.DeleteSlider(sliderId);
            return CommandResult(res);
        }
    }
}
