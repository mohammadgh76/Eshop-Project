using Common.Application;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Application.Order.AddItem
{
    public class AddOrderCommand : IBaseCommand
    {
        public AddOrderCommand(long inventoryId, int count, long userId)
        {
            InventoryId = inventoryId;
            Count = count;
            UserId = userId;
        }

        public long InventoryId { get; set; }
        public int Count { get; set; }
        public long UserId { get; set; }

    }
}
