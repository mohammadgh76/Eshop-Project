using Common.Application;
using Common.Application.FileUtil.Interfaces;
using Shop.Application._Utilities;
using Shop.Domain.SiteEntites.SiteEntiteisRepo;

namespace Shop.Application.SiteEntities.Slider.Edit
{
    internal class EditSliderCommandHandler : IBaseCommandHandler<EditSliderCommand>
    {
        private readonly ISliderRepo sliderRepo;
        private readonly ILocalFileService localService;

        public EditSliderCommandHandler(ISliderRepo sliderRepo, ILocalFileService localService)
        {
            this.sliderRepo = sliderRepo;
            this.localService = localService;
        }
        public async Task<OperationResult> Handle(EditSliderCommand request, CancellationToken cancellationToken)
        {
            var slider = await sliderRepo.GetTracking(request.SliderrId);
            if (slider == null) 
            {
                return OperationResult.NotFound();
            }

            string imagename = slider.ImageName;
            if (request.ImageFile is not null)
            {
             imagename = await localService.SaveFileAndGenerateName(request.ImageFile, Directories.BannerImages);
                
            }

            slider.Edit(request.Link, imagename, request.Tilte);
            await sliderRepo.Save();
            return OperationResult.Success();
        }
    }

}
