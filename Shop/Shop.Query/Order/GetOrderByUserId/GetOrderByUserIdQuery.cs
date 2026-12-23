using Common.Query;
using Microsoft.EntityFrameworkCore;
using Shop.Domain.OrderAgg.OrderRepo;
using Shop.Infrastructure.Persistent.Dapper;
using Shop.Infrastructure.Persistent.EF;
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
        private readonly DapperContext dapperContext;
        private readonly ShopContext shopContext;

        public GetOrderByUserIdQueryHandler(IOrderRepo orderRepo, DapperContext dapperContext, ShopContext shopContext)
        {
            this.orderRepo = orderRepo;
            this.dapperContext = dapperContext;
            this.shopContext = shopContext;
        }

        public async Task<OrderDTO> Handle(GetOrderByUserIdQuery request, CancellationToken cancellationToken)
        {
           var order = await orderRepo.GetCurrentUserOrder(request.UserId);
            if (order == null)
            {
                return null;
            }
            var orderDto = order.Map();

            orderDto.UserFullName = await shopContext.Users.Where(a => a.Id == orderDto.UserId)
                .Select(b => $"{b.Name} {b.Family}")
                .FirstAsync();
            orderDto.Items = await orderDto.MapOrderItemDTO(dapperContext);
            return orderDto;

        }
    }
}
