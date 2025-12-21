using Common.Query;
using Shop.Domain.OrderAgg.OrderRepo;
using Shop.Query.Order.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Query.Order.GetOrderByUserId
{
    public class GetOrderByUserIdQuery : IBaseQuery<OrderDTO>
    {
        public long UserId { get; set; }

        public GetOrderByUserIdQuery(long userId)
        {
            UserId = userId;
        }
    }

    public class GetOrderByUserIdQueryHandler : IBaseQueryHandler<GetOrderByUserIdQuery, OrderDTO>
    {
        private readonly IOrderRepo orderRepo;

        public GetOrderByUserIdQueryHandler(IOrderRepo orderRepo)
        {
            this.orderRepo = orderRepo;
        }

        public async Task<OrderDTO> Handle(GetOrderByUserIdQuery request, CancellationToken cancellationToken)
        {
           var order = await orderRepo.GetCurrentUserOrder(request.UserId);
            if (order == null)
            {
                return null;
            }
           var orderDto = order.Map();
           return orderDto;

        }
    }
}
