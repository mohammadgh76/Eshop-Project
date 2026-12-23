using Common.Application;
using Shop.Domain.OrderAgg;
using Shop.Domain.OrderAgg.OrderRepo;
using Shop.Domain.SellerAgg.SellerRepo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Shop.Application.Order.CreatOrder
{
    public class CreatOrderCommand : IBaseCommand
    {
        public CreatOrderCommand(long inventoryId, int count, long userId)
        {
            InventoryId = inventoryId;
            Count = count;
            UserId = userId;
        }

        public long InventoryId { get; set; }
        public int Count { get; set; }
        public long UserId { get; set; }
    }

    public class CreatOrderCommandHandler : IBaseCommandHandler<CreatOrderCommand>
    {
        private readonly IOrderRepo orderRepo;
        private readonly ISellerRepo sellerRepo;


        public CreatOrderCommandHandler(IOrderRepo orderRepo, ISellerRepo sellerRepo)
        {
            this.orderRepo = orderRepo;
            this.sellerRepo = sellerRepo;
        }

        public async Task<OperationResult> Handle(CreatOrderCommand request, CancellationToken cancellationToken)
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

            if (IsRequestCountExceedingInventory(inventory, order))
            {
                return OperationResult.Error("تعداد درخواستی محصول بیشتر از موجودی ماست");
            }

            order.AddItem(new OrderItem(request.InventoryId, request.Count, inventory.Price));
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

