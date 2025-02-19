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
        public EditInventoryCommand(long sellerId, long productId, int count, int price, int discountPercent, long id)
        {
            SellerId = sellerId;
            Count = count;
            Price = price;
            DiscountPercent = discountPercent;
            Id = id;
        }

        public long Id { get; set; }
        public long SellerId { get; internal set; }
        public int Count { get; private set; }
        public int Price { get; private set; }
        public int DiscountPercent { get; set; } = 0;
    }
}
