using Shop.Domain.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Domain.OrderAgg.OrderRepo
{
    public interface IOrderRepo : IBaseRepository<Order>
    {
        Task<Order> GetCurrentUserOrder(long id);
        void SaveCompelet();
    }
}
