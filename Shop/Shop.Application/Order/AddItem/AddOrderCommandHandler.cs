using Common.Application;
using Shop.Domain.OrderAgg;
using Shop.Domain.OrderAgg.OrderRepo;
using Shop.Domain.SellerAgg.SellerRepo;

namespace Shop.Application.Order.AddItem
{
    public class AddOrderCommandHandler : IBaseCommandHandler<AddOrderCommand>
    {
        private readonly IOrderRepo orderRepo;
        private readonly ISellerRepo sellerRepo;

        public AddOrderCommandHandler(IOrderRepo orderRepo, ISellerRepo sellerRepo)
        {
            this.orderRepo = orderRepo;
            this.sellerRepo = sellerRepo;
        }

        public async Task<OperationResult> Handle(AddOrderCommand request, CancellationToken cancellationToken)
        {
            var inventory = await sellerRepo.GetInventoryById(request.InventoryId);
            if (inventory == null)
            {
                return OperationResult.NotFound();
            }

            if (inventory.Count < request.Count)
            {
                return OperationResult.Error("تعداد درخواستی محصول بیشتر از موجودی ماست");
            }
            var order = await orderRepo.GetCurrentUserOrder(request.UserId);
            if (order == null)
            {
                order = new Domain.OrderAgg.Order(request.UserId);
                await orderRepo.Add(order);
            }

            if (IsRequestCountExceedingInventory(inventory,order))
            {
                return OperationResult.Error("تعداد درخواستی محصول بیشتر از موجودی ماست");
            }

            if (order.Items.Any(a=> a.InventoryId == request.InventoryId) == false)
            {
                order.AddItem(new OrderItem(request.InventoryId, request.Count, inventory.Price));
                orderRepo.Update(order);
                await orderRepo.Save();
                return OperationResult.Success();
            }
                var neworderItems = order.Items.FirstOrDefault(a=> a.InventoryId == request.InventoryId);
                neworderItems.IncreaseCount(request.Count);
                orderRepo.Update(order);
                await orderRepo.Save();
                return OperationResult.Success();
        }

        private bool IsRequestCountExceedingInventory(InventoryDtoDomain inventory, Domain.OrderAgg.Order order)
        {
            var orderItem = order.Items.FirstOrDefault(f => f.InventoryId == inventory.Id);
            if (orderItem == null) return false; // آیتمی با این شناسه در سفارش وجود ندارد
            return orderItem.Count > inventory.Count;
        }
    }
}
