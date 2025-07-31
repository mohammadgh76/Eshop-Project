using Common.Application;
using MediatR;
using Shop.Application.SiteEntities.Slider.Create;
using Shop.Application.SiteEntities.Slider.Delete;
using Shop.Application.SiteEntities.Slider.Edit;
using Shop.Query.SiteEntities.Banners.GetByList;
using Shop.Query.SiteEntities.Sliders.DTos;
using Shop.Query.SiteEntities.Sliders.GetById;
using Shop.Query.SiteEntities.Sliders.GetByList;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace Shop.Presentation.Facade.SiteEntities.Slider
{
    internal class SliderFacade : ISliderFacade
    {
        private readonly IMediator mediator;

        public SliderFacade(IMediator mediator)
        {
            this.mediator = mediator;
        }
        public Task<OperationResult> Create(CreateSliderCommand command)
        {
            return mediator.Send(command);
        }

        public Task<OperationResult> DeleteSlider(long sliderId)
        {
            return mediator.Send(new DeleteSliderCommand(sliderId));
        }

        public Task<OperationResult> Edit(EditSliderCommand command)
        {
            return mediator.Send(command);
        }

        public Task<SliderDTO> GetById(long id)
        {
            return mediator.Send(new GetSliderById(id));

        }

        public Task<List<SliderDTO>> GetByList()
        {
            return mediator.Send(new GetSliderByList());
        }
    }
}
