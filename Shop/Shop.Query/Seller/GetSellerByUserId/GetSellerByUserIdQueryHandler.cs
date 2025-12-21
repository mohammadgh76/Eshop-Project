using Common.Query;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructure.Persistent.EF;
using Shop.Query.Seller.DTOs;

namespace Shop.Query.Seller.GetSellerByUserId
{
    public class GetSellerByUserIdQueryHandler : IBaseQueryHandler<GetSellerByUserIdQuery, SellerDTO>
    {
        private readonly ShopContext shopContext;

        public GetSellerByUserIdQueryHandler(ShopContext shopContext)
        {
            this.shopContext = shopContext;
        }

        public async Task<SellerDTO> Handle(GetSellerByUserIdQuery request, CancellationToken cancellationToken)
        {
            var user = await shopContext.Sellers.FirstOrDefaultAsync(a => a.UserId == request.UserId, cancellationToken);

            return user.Map();
        }
    }
}
