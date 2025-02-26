using Common.Query;
using Common.Query.Filters;
using Shop.Infrastructure.Persistent.EF;
using Shop.Query.Seller.DTOs;
using Shop.Query.Seller;
using Shop.Query.User.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Shop.Query.User.GetbyFilter
{
    public class GetUserByFilter : QueryFilter<UserFilterResult, UserFilterParams>
    {
        public GetUserByFilter(UserFilterParams Filterparam) : base(Filterparam)
        {
        }
    }

    public class GetUserByFilterHandler : IBaseQueryHandler<GetUserByFilter, UserFilterResult>
    {
        private readonly ShopContext shopContext;

        public GetUserByFilterHandler(ShopContext shopContext)
        {
            this.shopContext = shopContext;
        }

        public async Task<UserFilterResult> Handle(GetUserByFilter request, CancellationToken cancellationToken)
        {
            var @params = request.Filterparam;

            var users = shopContext.Users.OrderByDescending(a => a.Id).AsQueryable();

            if (@params.PhoneNumber != null)
            {
                users.Where(s => s.PhoneNumber.Contains(@params.PhoneNumber));
            }

            if (@params.Email != null)
            {
                users.Where(s => s.Email.Contains(@params.Email));
            }

            if (@params.Id != null)
            {
                users.Where(s => s.Id == @params.Id);
            }
            var skip = (@params.PageId - 1) * @params.Take;

            var model = new UserFilterResult()
            {
                Data = await users.Skip(skip).Take(@params.Take).Select(s => s.MapUserToUserFilterData()).ToListAsync(cancellationToken),
                FilterParam = @params
            };

            model.GeneratePaging(users, @params.Take, @params.PageId);
            return model;
        }
    }
}
