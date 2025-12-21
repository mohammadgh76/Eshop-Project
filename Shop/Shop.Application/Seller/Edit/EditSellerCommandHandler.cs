using Common.Application;
using Shop.Domain.SellerAgg.SellerDomainServices;
using Shop.Domain.SellerAgg.SellerRepo;

namespace Shop.Application.Seller.Edit
{
    public class EditSellerCommandHandler : IBaseCommandHandler<EditSellerCommand>
    {
        private readonly ISellerRepo sellerRepo;
        private readonly ISellerDomainService sellerDomainService;

        public EditSellerCommandHandler(ISellerRepo sellerRepo, ISellerDomainService sellerDomainService)
        {
            this.sellerRepo = sellerRepo;
            this.sellerDomainService = sellerDomainService;
        }

        public async Task<OperationResult> Handle(EditSellerCommand request, CancellationToken cancellationToken)
        {
            var seller = await sellerRepo.GetTracking(request.Id);
            if (seller == null)
            {
                return OperationResult.NotFound();
            }

            seller.Edit(request.ShopName, request.NationalCode, sellerDomainService, request.sellerStatus);
            await sellerRepo.Save();
            return OperationResult.Success();
        }
    }
}
