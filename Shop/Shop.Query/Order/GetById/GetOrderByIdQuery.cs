using Common.Query;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructure.Persistent.Dapper;
using Shop.Infrastructure.Persistent.EF;
using Shop.Query.Order.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Query.Order.GetById
{
    public class GetOrderByIdQuery : IBaseQuery<OrderDTO>
    {
        public GetOrderByIdQuery(long orderId)
        {
            OrderId = orderId;
        }

        public  long OrderId { get; set; }
    }

    public class GetOrderByIdQueryHandler : IBaseQueryHandler<GetOrderByIdQuery, OrderDTO>
    {
        private readonly DapperContext dapperContext;
        private readonly ShopContext shopContext;

        public GetOrderByIdQueryHandler(DapperContext dapperContext, ShopContext shopContext)
        {
            this.dapperContext = dapperContext;
            this.shopContext = shopContext;
        }

        public async Task<OrderDTO> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
        {
            var order = await shopContext.Orders.FirstOrDefaultAsync(a=> a.Id == request.OrderId, cancellationToken);
            var orderDto = order.Map();

            orderDto.UserFullName = await shopContext.Users.Where(a => a.Id == orderDto.UserId)
                .Select(b => $"{b.Name} {b.Family}")
                .FirstAsync();

            orderDto.Items = await orderDto.MapOrderItemDTO(dapperContext);
            return orderDto;
        }
    }
}
