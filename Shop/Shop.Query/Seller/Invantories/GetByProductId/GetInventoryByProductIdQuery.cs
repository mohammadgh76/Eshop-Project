using Common.Query;
using Dapper;
using Microsoft.EntityFrameworkCore;
using Shop.Domain.ProductAgg;
using Shop.Infrastructure.Persistent.Dapper;
using Shop.Query.Seller.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Query.Seller.Invantories.GetByProductId
{
    public class GetInventoryByProductIdQuery: IBaseQuery<List<InventoryDTO>>
    {
        public long ProductId { get; set; }

        public GetInventoryByProductIdQuery(long productId)
        {
            ProductId = productId;
        }
    }

    public class GetInventoryByProductIdQueryHandler : IBaseQueryHandler<GetInventoryByProductIdQuery, List<InventoryDTO>>
    {
        private readonly DapperContext dapperContext;

        public GetInventoryByProductIdQueryHandler(DapperContext dapperContext)
        {
            this.dapperContext = dapperContext;
        }

        public async Task<List<InventoryDTO>> Handle(GetInventoryByProductIdQuery request, CancellationToken cancellationToken)
        {
            using var connection = dapperContext.CreateConnetction();
            var sql = @$"SELECT i.Id, i.SellerId , i.ProductId ,i.Count , i.Price , i.DiscountPercent , s.ShopName ,
                        p.Title as ProductTitle,p.ImageName as ProductImage
            FROM 
            {dapperContext.Inventories} i inner join {dapperContext.sellers} s on i.SellerId=s.Id  
            inner join {dapperContext.products} p on i.ProductId=p.Id WHERE ProductId=@productId";
            var result = await connection.QueryAsync<InventoryDTO>(sql, new { productId = request.ProductId });
            return result.ToList();
        }
    }
}
