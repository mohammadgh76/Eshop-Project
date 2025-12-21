using Common.Query;
using Shop.Query.Seller.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Query.Seller.Invantories.GetLists
{
    public class GetInventoryListsQuery : IBaseQuery<List<InventoryDTO>>
    {
        public long SellerId { get; set; }
        public GetInventoryListsQuery(long sellerId)
        {
            SellerId = sellerId;
        }
    }
}
