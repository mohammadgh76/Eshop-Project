using Common.Application;
using Common.Application.FileUtil.Interfaces;
using Shop.Application._Utilities;
using Shop.Domain.SiteEntites.SiteEntiteisRepo;

namespace Shop.Application.SiteEntities.Banner.Create
{
    internal class CreateSliderCommandHandler : IBaseCommandHandler<CreateBannerCommand>
    {
        private readonly IBannerRepo bannerRepo;
        private readonly ILocalFileService localService;

        public CreateSliderCommandHandler(IBannerRepo bannerRepo, ILocalFileService localService)
        {
            this.bannerRepo = bannerRepo;
            this.localService = localService;
        }

        public async Task<OperationResult> Handle(CreateBannerCommand request, CancellationToken cancellationToken)
        {
            var imagename = await localService.SaveFileAndGenerateName(request.ImageFile, Directories.BannerImages);

            var banner = new Shop.Domain.SiteEntites.Banner(request.Link, imagename, request.possition);

            await bannerRepo.Add(banner);
            await bannerRepo.Save();
            return OperationResult.Success();

        }
    }

}
