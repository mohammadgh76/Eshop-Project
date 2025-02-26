using Shop.Domain.OrderAgg.ValueObjects;
using Shop.Domain.OrderAgg;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Common.Query;
using Common.Query.Filters;
using Shop.Domain.CommentAgg;

namespace Shop.Query.Order.DTOs
{
    public class OrderDTO : BaseDTO
    {
        public long UserId { get; set; }
        public string UserFullName { get; set; }
        public OrderStatus Status { get; set; }
        public OrderDiscount? Discount { get; set; }
        public OrderAddress? Address { get; set; }
        public ShippingMethod? ShippingMethod { get; set; }
        public List<OrderItemDTO> Items { get; set; }
        public DateTime? LastUpdate { get; set; }

    }

    public class OrderItemDTO : BaseDTO
    {
        public string ProductTitle { get; set; }
        public string ProductImageName { get; set; }
        public string ProductSlug { get; set; }
        public string ShopName { get; set; }
        public long OrderId { get;  set; }
        public long InventoryId { get;  set; }
        public int Count { get;  set; }
        public int Price { get; set; }
        public int TotalPrice => Price * Count;
    }

    public class OrderFilterData : BaseDTO
    {
        public long UserId { get; set; }
        public string UserFullName { get; set; }
        public string City { get;  set; }
        public string Province { get; set; }
        public OrderStatus OrderStatus { get; set; }
        public string ShippingType { get; set; }
        public int TotalPrice { get; set; }
        public int TotalItem {  get; set; }
    }



    public class OrderFilterParams : BaseFilterParam
    {
        public long UserId { get; set; }
        public OrderStatus OrderStatus { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
       // public string City { get; set; }
       // public string Province { get; set; }
    }

    public class OrderFilterResult : BaseFilter<OrderFilterData, OrderFilterParams>
    {

    }
}
