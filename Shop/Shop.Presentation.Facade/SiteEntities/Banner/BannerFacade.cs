using Common.Application;
using MediatR;
using Shop.Application.SiteEntities.Banner.Create;
using Shop.Application.SiteEntities.Banner.Delete;
using Shop.Application.SiteEntities.Banner.Edit;
using Shop.Query.SiteEntities.Banners.DTOs;
using Shop.Query.SiteEntities.Banners.GetById;
using Shop.Query.SiteEntities.Banners.GetByList;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace Shop.Presentation.Facade.SiteEntities.Banner
{
    internal class BannerFacade : IBannerFacade
    {
        private readonly IMediator mediator;

        public BannerFacade(IMediator mediator)
        {
            this.mediator = mediator;
        }

        public Task<OperationResult> Create(CreateBannerCommand command)
        {
            return mediator.Send(command);
        }

        public Task<OperationResult> DeleteBanner(long id)
        {
            return mediator.Send(new DeleteBannerCommand(id));
        }

        public Task<OperationResult> Edit(EditBannerCommand command)
        {
            return mediator.Send(command);
        }

        public Task<BannerDTO> GetById(long id)
        {
            return mediator.Send(new GetBannerById(id));
        }

        public Task<List<BannerDTO>> GetByList()
        {
            return mediator.Send(new GetBannerByList());

        }
    }
}
