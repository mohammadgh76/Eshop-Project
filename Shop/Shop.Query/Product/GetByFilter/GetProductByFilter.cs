using Common.Query;
using Common.Query.Filters;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructure.Persistent.EF;
using Shop.Query.Product.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Query.Product.GetByFilter
{
    public class GetProductByFilter : QueryFilter<ProductFilterResult, ProductDataParams>
    {
        //public GetProductByFilter(ProductDataParams Filterparam) : base(Filterparam)
        //{
        //}

        public GetProductByFilter(ProductDataParams dataParams) : base(dataParams)
        {
            
        }
    }

    public class GetProductByFilterHandler : IBaseQueryHandler<GetProductByFilter, ProductFilterResult>
    {
        private readonly ShopContext shopContext;

        public GetProductByFilterHandler(ShopContext shopContext)
        {
            this.shopContext = shopContext;
        }

        public async Task<ProductFilterResult> Handle(GetProductByFilter request, CancellationToken cancellationToken)
        {
            var @params = request.Filterparam;
            var res = shopContext.Products.OrderByDescending(a => a.Id).AsQueryable();

            if (!string.IsNullOrWhiteSpace(@params.Slug))
            {
                res.Where(a=> a.Slug == @params.Slug);
            }

            if (string.IsNullOrWhiteSpace(@params.Title) == false)
                res = res.Where(r => r.Title.Contains(@params.Title));

            if (@params.Id != null)
                res = res.Where(r => r.Id == @params.Id);

            var skip = (@params.PageId - 1) * @params.Take;

            var model = new ProductFilterResult()
            {
                Data = res.Skip(skip).Take(@params.Take).Select(a => a.MapProductToFilterDataDto()).ToList(),
                FilterParam = @params,
            };

            model.GeneratePaging(res, @params.Take, @params.PageId);
            return model;
        }
    }
}
