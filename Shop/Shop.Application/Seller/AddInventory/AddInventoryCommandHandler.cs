using Common.Application;
using Shop.Domain.SellerAgg.SellerRepo;

namespace Shop.Application.Seller.AddInventory
{
    internal class AddInventoryCommandHandler : IBaseCommandHandler<AddInventoryCommand>
    {
        private readonly ISellerRepo sellerRepo;

        public AddInventoryCommandHandler(ISellerRepo sellerRepo)
        {
            this.sellerRepo = sellerRepo;
        }

        public async Task<OperationResult> Handle(AddInventoryCommand request, CancellationToken cancellationToken)
        {
            var seller = await sellerRepo.GetTracking(request.SellerId);
            if (seller == null)
            {
                return OperationResult.NotFound();
            }

            seller.AddInventory(new Domain.SellerAgg.SellerInventory(   request.ProductId, request.Count, 
                                                                        request.Price, request.DiscountPercent));
            await sellerRepo.Save();
            return OperationResult.Success();
        }
    }
}
