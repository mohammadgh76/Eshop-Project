using Shop.Domain.OrderAgg;
using Shop.Domain.OrderAgg.OrderRepo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Infrastructure.Persistent.EF.OrderAgg
{
    public class OrderRepository : BaseRepository<Order>, IOrderRepo
    {
        public OrderRepository(ShopContext context) : base(context)
        {
        }
        public async Task<Order> GetCurrentUserOrder(long id)
        {
            return Context.Orders.FirstOrDefault(a => a.UserId == id);
        }

        public void SaveCompelet()
        {
            Context.SaveChanges();
        }
    }
}
