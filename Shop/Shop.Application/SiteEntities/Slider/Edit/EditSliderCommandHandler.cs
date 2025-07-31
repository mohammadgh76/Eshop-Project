using Common.Application;
using Common.Application.FileUtil.Interfaces;
using Microsoft.AspNetCore.Http;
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
            var slider = await sliderRepo.GetTracking(request.Id);
            if (slider == null)
                return OperationResult.NotFound();
            var imageName = slider.ImageName;
            var oldImage = slider.ImageName;
            if (request.ImageFile != null)
                imageName = await localService
                    .SaveFileAndGenerateName(request.ImageFile, Directories.SliderImages);

            slider.Edit(request.Title, imageName, request.Link);

            await sliderRepo.Save();
            DeleteOldImage(request.ImageFile, oldImage);
            return OperationResult.Success();
        }

        private void DeleteOldImage(IFormFile? imageFile, string oldImage)
        {
            if (imageFile != null)
                localService.DeleteFile(Directories.SliderImages, oldImage);
        }
    }
    }

