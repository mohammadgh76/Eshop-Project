using Common.Query;
using Dapper;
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
            var sql = $"SELECT i.Id,i.SellerId, i.Price,i.Count,i.DiscountPercent,i.CreationDate " +
                $"s.ShopNmae," +
                $"p.Title as ProductImage, p.ProductImage " +
                $"FROM" +
                $" {dapperContext.Inventories} i " +
                $"INNER JOIN {dapperContext.sellers} ON i.SellerId= s.Id" +
                $"INNER JOIN {dapperContext.products} p ON i.ProductId = p.Id" +
                $"WHERE i.SellerId=@SellerId";

            var res = await connection.QueryAsync<InventoryDTO>(sql, new { id = request.SellerId });
            return res.ToList();
        }
    }
}
