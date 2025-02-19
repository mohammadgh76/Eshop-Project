using Common.Application;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Application.Seller.AddInventory
{
    public class AddInventoryCommand : IBaseCommand
    {
        public AddInventoryCommand(long sellerId, long productId, int count, int price, int discountPercent)
        {
            SellerId = sellerId;
            ProductId = productId;
            Count = count;
            Price = price;
            DiscountPercent = discountPercent;
        }

        public long SellerId { get; internal set; }
        public long ProductId { get; private set; }
        public int Count { get; private set; }
        public int Price { get; private set; }
        public int DiscountPercent { get; set; } = 0;
    }
}
