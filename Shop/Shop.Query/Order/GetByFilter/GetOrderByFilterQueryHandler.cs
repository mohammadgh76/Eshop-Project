using Common.Query;
using Shop.Infrastructure.Persistent.EF;
using Shop.Query.Order.DTOs;

namespace Shop.Query.Order.GetByFilter
{
    public class GetOrderByFilterQueryHandler : IBaseQueryHandler<GetOrderByFilterQuery, OrderFilterResult>
    {
        private readonly ShopContext shopContext;

        public GetOrderByFilterQueryHandler(ShopContext shopContext)
        {
            this.shopContext = shopContext;
        }

        public async Task<OrderFilterResult?> Handle(GetOrderByFilterQuery request, CancellationToken cancellationToken)
        {
            var @params = request.Filterparam;
            var result =  shopContext.Orders.OrderByDescending(a=> a.Id).AsQueryable();

            if (@params.OrderStatus != null)
            {
                result = result.Where(a => a.Status == @params.OrderStatus);
            }

            if (@params.UserId != null)
            {
                result = result.Where(a => a.UserId == @params.UserId);
            }

            if (@params.StartDate != null)
            {
                result = result.Where(a => a.CreationDate.Date >= @params.StartDate.Date);
            }

            if (@params.EndDate != null)
            {
                result = result.Where(a => a.CreationDate.Date <= @params.EndDate.Date);
            }

            var skip = (@params.PageId - 1) * @params.Take;
            var model = new OrderFilterResult()
            {
                Data =  result.Skip(skip).Take(@params.Take).Select(a => a.MapFilterData(shopContext)).ToList(),
                FilterParam = request.Filterparam
            };

            model.GeneratePaging(result, @params.Take, @params.PageId);
            return model;
        }
    }
}
