using Shop.Domain.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Domain.SellerAgg.SellerRepo
{
    public interface ISellerRepo : IBaseRepository<Seller>
    {
        Task<InventoryDtoDomain> GetInventoryById(long id);
        Task<bool> ExistsSelllerDetailsAsync(Expression<Func<Seller?, bool>> expression);

    }


    public class InventoryDtoDomain
    {
        public long Id;
        public long SellerId { get;  set; }
        public long ProductId { get;  set; }
        public int Count { get;  set; }
        public int Price { get;  set; }
    }
}
