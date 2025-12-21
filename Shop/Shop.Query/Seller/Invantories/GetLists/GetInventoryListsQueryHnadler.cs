using Common.Query;
using Dapper;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructure.Persistent.Dapper;
using Shop.Query.Seller.DTOs;

namespace Shop.Query.Seller.Invantories.GetLists
{
    public class GetInventoryListsQueryHnadler : IBaseQueryHandler<GetInventoryListsQuery, List<InventoryDTO>>
    {
        private readonly DapperContext dapperContext;

        public GetInventoryListsQueryHnadler(DapperContext dapperContext)
        {
            this.dapperContext = dapperContext;
        }

        public async Task<List<InventoryDTO>> Handle(GetInventoryListsQuery request, CancellationToken cancellationToken)
        {
            using var connection = dapperContext.CreateConnetction();

            var sql = @$"SELECT i.Id, i.SellerId , i.ProductId ,i.Count , i.Price, i.DiscountPercent , s.ShopName ,
                        p.Title as ProductTitle,p.ImageName as ProductImage
            FROM 
            {dapperContext.Inventories} i inner join {dapperContext.sellers} s on i.SellerId=s.Id  
            inner join {dapperContext.products} p on i.ProductId=p.Id WHERE i.SellerId=@sellerId";

            var res = await connection.QueryAsync<InventoryDTO>(sql, new { sellerId = request.SellerId });
            return res.ToList();
        }
    }
}
