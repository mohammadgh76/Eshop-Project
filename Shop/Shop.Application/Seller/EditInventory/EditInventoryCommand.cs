using Common.Application;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Application.Seller.EditInventory
{
    public class EditInventoryCommand : IBaseCommand
    {
        public EditInventoryCommand(long sellerId, long productId, int count, int price, int discountPercent, long inventoryId)
        {
            SellerId = sellerId;
            Count = count;
            Price = price;
            DiscountPercent = discountPercent;
            InventoryId = inventoryId;
        }

        public long InventoryId { get; set; }
        public long SellerId { get;  set; }
        public int Count { get;  set; }
        public int Price { get;  set; }
        public int DiscountPercent { get; set; } = 0;
    }
}
