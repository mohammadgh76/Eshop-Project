using Common.Query;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructure.Persistent.EF;
using Shop.Query.Seller.DTOs;

namespace Shop.Query.Seller.GetByFilter
{
    public class GetSellersByFilterHandler : IBaseQueryHandler<GetSellersByFilter, SellerFilterResult>
    {
        private readonly ShopContext shopContext;

        public GetSellersByFilterHandler(ShopContext shopContext)
        {
            this.shopContext = shopContext;
        }
        public async Task<SellerFilterResult> Handle(GetSellersByFilter request, CancellationToken cancellationToken)
        {
            var @params = request.Filterparam;
            var seller = shopContext.Sellers.OrderByDescending(a=> a.Id).AsQueryable();

            if (@params.ShopName != null)
            {
                seller.Where(s => s.ShopName.Contains(@params.ShopName));
            }

            if (@params.NationalCode != null)
            {
                seller.Where(s => s.NationalCode.Contains(@params.NationalCode));
            }

            var skip = (@params.PageId - 1 )* @params.Take;

            var model = new SellerFilterResult()
            {
                Data = await seller.Skip(skip).Take(@params.Take).Select(s => s.Map()).ToListAsync(cancellationToken),
                FilterParam = @params
            };

            model.GeneratePaging(seller, @params.Take, @params.PageId);
            return model;
        }
    }
}
