using Common.Application;
using Shop.Domain.SellerAgg.SellerRepo;

namespace Shop.Application.Seller.EditInventory
{
    internal class EditInventoryCommandHandler : IBaseCommandHandler<EditInventoryCommand>
    {
        private readonly ISellerRepo sellerRepo;

        public EditInventoryCommandHandler(ISellerRepo sellerRepo)
        {
            this.sellerRepo = sellerRepo;
        }

        public async Task<OperationResult> Handle(EditInventoryCommand request, CancellationToken cancellationToken)
        {
            var seller = await sellerRepo.GetTracking(request.Id);
            if (seller == null)
            {
                return OperationResult.NotFound();
            }

            seller.EditInventory(request.Id, request.Count, request.Price, request.DiscountPercent);
            await sellerRepo.Save();
            return OperationResult.Success();
        }
    }
}
