using Common.Query.Filters;
using Shop.Query.Comment.DTOs;
using Shop.Query.Order.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Query.Order.GetByFilter
{
    public class GetOrderByFilterQuery : QueryFilter<OrderFilterResult, OrderFilterParams>
    {
        public GetOrderByFilterQuery(OrderFilterParams Filterparam) : base(Filterparam)
        {
        }
    }
}
