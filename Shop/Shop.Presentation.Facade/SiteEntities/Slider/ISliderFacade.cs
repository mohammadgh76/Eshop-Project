using Common.Application;
using Shop.Application.SiteEntities.Banner.Create;
using Shop.Application.SiteEntities.Banner.Edit;
using Shop.Application.SiteEntities.Slider.Create;
using Shop.Application.SiteEntities.Slider.Delete;
using Shop.Application.SiteEntities.Slider.Edit;
using Shop.Query.SiteEntities.Banners.DTOs;
using Shop.Query.SiteEntities.Sliders.DTos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Presentation.Facade.SiteEntities.Slider
{
    public interface ISliderFacade
    {

        Task<OperationResult> Create(CreateSliderCommand command);
        Task<OperationResult> Edit(EditSliderCommand command);
        Task<OperationResult> DeleteSlider(long sliderId);

        Task<SliderDTO> GetById(long id);
        Task<List<SliderDTO>> GetByList();
    }
}
