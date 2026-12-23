using Common.Application;
using Shop.Domain.OrderAgg.OrderRepo;
using Shop.Domain.SellerAgg.SellerRepo;

namespace Shop.Application.Order.IncreaseOrderItemCounts
{
    public class IncreaseOrderItemCountCommandHandler : IBaseCommandHandler<IncreaseOrderItemCountCommand>
    {
        private readonly IOrderRepo orderRepo;

        public IncreaseOrderItemCountCommandHandler(IOrderRepo orderRepo, ISellerRepo sellerRepo)
        {
            this.orderRepo = orderRepo;
        }
        public async Task<OperationResult> Handle(IncreaseOrderItemCountCommand request, CancellationToken cancellationToken)
        {
            var currentOrder = await orderRepo.GetTracking(request.UserId);
            if (currentOrder == null)
            {
                return OperationResult.NotFound();
            }

            currentOrder.IncreaseItemCount(request.Count, request.ItemId);
            orderRepo.Update(currentOrder);
            await orderRepo.Save();
            return OperationResult.Success();
        }
    }
}



