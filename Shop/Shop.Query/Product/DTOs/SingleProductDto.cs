using Shop.Query.Seller.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Query.Product.DTOs
{
    public class SingleProductDto
    {
        public ProductDto ProductDto { get; set; }
        public List<InventoryDTO> Inventories { get; set; }
    }
}
