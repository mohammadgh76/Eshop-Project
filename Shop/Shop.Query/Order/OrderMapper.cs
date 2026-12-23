using Dapper;
using Shop.Domain.OrderAgg;
using Shop.Infrastructure.Persistent.Dapper;
using Shop.Infrastructure.Persistent.EF;
using Shop.Query.Order.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace Shop.Query.Order
{
    public static class OrderMapper
    {

        public static OrderDTO Map(this Domain.OrderAgg.Order order)
        {
            return new OrderDTO()
            {
                Id = order.Id,
                UserId = order.UserId,
                Address = order.Address,
                Items = new List<OrderItemDTO>(),
                ShippingMethod = order.ShippingMethod,
                Discount = order.Discount,
                Status = order.Status,
                LastUpdate = order.LastUpdate,
                UserFullName = "order.Address.Name",
                DateTime = order.CreationDate,
                

            };
        }

        public static OrderFilterData MapFilterData(this Domain.OrderAgg.Order order, ShopContext shopContext)
        {
            var fullname = shopContext.Users.Where(a=> a.Id == order.UserId).Select(b=> $"{b.Name} + {b.Family}").First();
            return new OrderFilterData()
            {
                Id = order.Id,
                UserId = order.UserId,
                UserFullName = fullname,
                City = order.Address.City,
                Province = order.Address.Shire,
                OrderStatus = order.Status,
                ShippingType = order.ShippingMethod.ShippingType,
                TotalItem = order.ItemCount,
                TotalPrice = order.TotalPrice,
                DateTime = order.CreationDate

            };
        }

        public static async Task<List<OrderItemDTO>> MapOrderItemDTO(this OrderDTO orderDTO, DapperContext dapperContext)
        {
            var model = new List<OrderItemDTO>();
            using var Connection = dapperContext.CreateConnetction();

            var sql = @$"SELECT o.Id, s.ShopName ,o.OrderId, o.InventoryId, o.Count, o.Price,
                          p.Title as ProductTitle , p.Slug as ProductSlug ,
                          p.ImageName as ProductImageName
                    FROM {dapperContext.orderItems} o
                    Inner Join {dapperContext.Inventories} i on o.InventoryId = i.Id
                    Inner Join {dapperContext.products} p on i.ProductId = p.Id
                    Inner Join {dapperContext.sellers} s on i.SellerId=s.Id
                    Where o.OrderId=@orderId";

            var result = await Connection.QueryAsync<OrderItemDTO>(sql, new { orderId = orderDTO.Id});
            return result.ToList();
        }


    //    var model = new List<OrderItemDTO>();
    //    using var connection = dapperContext.CreateConnection();

    //    var sql = @$"
    //        SELECT s.ShopName, o.OrderId, o.InventoryId, o.Count, o.Price, 
    //               p.Title AS Product_Title,
    //               p.ImageName AS Product_ImageName,
    //               p.Slug AS Product_Slug
    //        FROM {dapperContext.Orders} AS o
    //        INNER JOIN {dapperContext.Inventories} AS i ON o.InventoryId = i.Id
    //        INNER JOIN {dapperContext.Products} AS p ON i.ProductId = p.Id
    //        INNER JOIN 
    //        {dapperContext.Sellers} AS s ON p.SellerId = s.Id
    //        WHERE o.OrderId = @OrderId

    //        ";

    //var result = await connection.QueryAsync<OrderItemDTO>(sql, new { OrderId });

    }
}
