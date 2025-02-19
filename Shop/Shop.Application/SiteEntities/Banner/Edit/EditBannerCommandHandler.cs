using Common.Application;
using Common.Application.FileUtil.Interfaces;
using Shop.Application._Utilities;
using Shop.Domain.SiteEntites.SiteEntiteisRepo;

namespace Shop.Application.SiteEntities.Banner.Edit
{
    internal class EditBannerCommandHandler : IBaseCommandHandler<EditBannerCommand>
    {
        private readonly IBannerRepo bannerRepo;
        private readonly ILocalFileService localService;

        public EditBannerCommandHandler(IBannerRepo bannerRepo, ILocalFileService localService)
        {
            this.bannerRepo = bannerRepo;
            this.localService = localService;
        }
        public async Task<OperationResult> Handle(EditBannerCommand request, CancellationToken cancellationToken)
        {
            var banner = await bannerRepo.GetTracking(request.BannerId);
            if (banner == null) 
            {
                return OperationResult.NotFound();
            }

            string imagename = banner.ImageName;
            if (request.ImageFile is not null)
            {
             imagename = await localService.SaveFileAndGenerateName(request.ImageFile, Directories.BannerImages);
                
            }

            banner.Edit(request.Link, imagename, request.possition);
            await bannerRepo.Save();
            return OperationResult.Success();
        }
    }

}
