using Common.Query;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Query.Seller.DTOs
{
    public class InventoryDTO : BaseDTO
    {
        public long SellerId { get;  set; }
        public long ProductId { get;  set; }
        public string ProductTitle { get; set; }
        public string ProductImage { get; set; }
        public int Count { get; set; }
        public int Price { get; set; }
        public int DiscountPercent { get; set; } = 0;
    }
}
