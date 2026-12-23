using Common.Application;
using Shop.Domain.OrderAgg.OrderRepo;

namespace Shop.Application.Order.DecreaseOrderItemCount
{
    public class DecreaseOrderItemCountCommandHandler : IBaseCommandHandler<DecreaseOrderItemCountCommand>
    {
        private readonly IOrderRepo orderRepo;

        public DecreaseOrderItemCountCommandHandler(IOrderRepo orderRepo)
        {
            this.orderRepo = orderRepo;
        }
        public async Task<OperationResult> Handle(DecreaseOrderItemCountCommand request, CancellationToken cancellationToken)
        {
            var currentOrder = await orderRepo.GetTracking(request.UserId);
            if (currentOrder == null)
            {
                return OperationResult.NotFound();
            }

            currentOrder.DecreaseItemCount(request.Count, request.ItemId);
            orderRepo.Update(currentOrder);
            await orderRepo.Save();
            return OperationResult.Success();
        }
    }
}