using Common.Application;
using Shop.Domain.SellerAgg.SellerRepo;

namespace Shop.Application.Seller.EditInventory
{
    public class EditInventoryCommandHandler : IBaseCommandHandler<EditInventoryCommand>
    {
        private readonly ISellerRepo sellerRepo;

        public EditInventoryCommandHandler(ISellerRepo sellerRepo)
        {
            this.sellerRepo = sellerRepo;
        }

        public async Task<OperationResult> Handle(EditInventoryCommand request, CancellationToken cancellationToken)
        {
            var seller = await sellerRepo.GetTracking(request.SellerId);
            if (seller == null)
            {
                return OperationResult.NotFound();
            }

            seller.EditInventory(request.InventoryId, request.Count, request.Price, request.DiscountPercent);
            await sellerRepo.Save();
            return OperationResult.Success();
        }
    }
}
