using Common.Application;
using Common.Application.FileUtil.Interfaces;
using Shop.Application._Utilities;
using Shop.Domain.SiteEntites.SiteEntiteisRepo;

namespace Shop.Application.SiteEntities.Slider.Create
{
    internal class CreateSliderCommandHandler : IBaseCommandHandler<CreateSliderCommand>
    {
        private readonly ISliderRepo sliderRepo;
        private readonly ILocalFileService localService;

        public CreateSliderCommandHandler(ISliderRepo sliderRepo, ILocalFileService localService)
        {
            this.sliderRepo = sliderRepo;
            this.localService = localService;
        }

        public async Task<OperationResult> Handle(CreateSliderCommand request, CancellationToken cancellationToken)
        {
            var imagename = await localService.SaveFileAndGenerateName(request.ImageFile, Directories.BannerImages);

            var slider = new Shop.Domain.SiteEntites.Slider(request.Link, imagename, request.Tilte);

            await sliderRepo.Add(slider);
            await sliderRepo.Save();
            return OperationResult.Success();

        }
    }

}
