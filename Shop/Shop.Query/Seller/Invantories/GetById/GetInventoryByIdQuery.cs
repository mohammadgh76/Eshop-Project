using Common.Query;
using Shop.Query.Seller.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Query.Seller.Invantories.GetById
{
    public class GetInventoryByIdQuery : IBaseQuery<InventoryDTO>
    {
        public long InventoryId { get; set; }

        public GetInventoryByIdQuery(long inventoryId)
        {
            InventoryId = inventoryId;
        }
    }
}
