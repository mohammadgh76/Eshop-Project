using Common.Application;
using Shop.Domain.SiteEntites.SiteEntiteisRepo;

namespace Shop.Application.SiteEntities.Slider.Delete
{
    public class DeleteSliderCommandHandler : IBaseCommandHandler<DeleteSliderCommand>
    {
        private readonly ISliderRepo sliderRepo;

        public DeleteSliderCommandHandler(ISliderRepo sliderRepo)
        {
            this.sliderRepo = sliderRepo;
        }

        public async Task<OperationResult> Handle(DeleteSliderCommand request, CancellationToken cancellationToken)
        {
            var res = await sliderRepo.GetAsync(request.SliderId);
            if (res == null)
            {
                return OperationResult.NotFound();
            }

            sliderRepo.Delete(res);
            await sliderRepo.Save();

            return OperationResult.Success();   
        }
    }
}
