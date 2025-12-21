using Common.Application;
using Shop.Domain.SiteEntites.SiteEntiteisRepo;

namespace Shop.Application.SiteEntities.Banner.Delete
{
    public class DeleteBannerCommandHandler : IBaseCommandHandler<DeleteBannerCommand>
    {
        private readonly IBannerRepo bannerRepo;

        public DeleteBannerCommandHandler(IBannerRepo bannerRepo)
        {
            this.bannerRepo = bannerRepo;
        }

        public async Task<OperationResult> Handle(DeleteBannerCommand request, CancellationToken cancellationToken)
        {
            var banner = await bannerRepo.GetAsync(request.Id);
            if (banner == null)
            {
                return OperationResult.NotFound();
            }

            bannerRepo.Delete(banner);
            await bannerRepo.Save();

            return OperationResult.Success();
        }
    }
}
