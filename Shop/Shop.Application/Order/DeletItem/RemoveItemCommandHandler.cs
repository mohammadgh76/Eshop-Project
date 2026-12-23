using Common.Application;
using Shop.Domain.OrderAgg.OrderRepo;
using System.Drawing.Text;

namespace Shop.Application.Order.DeletItem
{
    public class RemoveItemCommandHandler : IBaseCommandHandler<RemoveItemCommand>
    {
        private readonly IOrderRepo orderRepo;

        public RemoveItemCommandHandler(IOrderRepo orderRepo)
        {
            this.orderRepo = orderRepo;
        }

        public async Task<OperationResult> Handle(RemoveItemCommand request, CancellationToken cancellationToken)
        {
           var currentorder = await orderRepo.GetCurrentUserOrder(request.UserId);
            if (currentorder == null) 
            {
                return OperationResult.NotFound();
            }

            currentorder.RemoveItem(request.ItemId);
            orderRepo.Update(currentorder);
            await orderRepo.Save();
            return OperationResult.Success();
        }
    }
}
