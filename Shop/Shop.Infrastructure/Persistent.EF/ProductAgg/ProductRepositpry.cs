using Shop.Domain.ProductAgg;
using Shop.Domain.ProductAgg.ProductRepo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Infrastructure.Persistent.EF.ProductAgg
{
    public class ProductRepositpry : BaseRepository<Product>, IProductRepo
    {
        public ProductRepositpry(ShopContext context) : base(context)
        {
        }
    }
}
