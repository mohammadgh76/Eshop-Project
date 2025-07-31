using Common.Query;
using Dapper;
using Shop.Infrastructure.Persistent.Dapper;
using Shop.Query.Seller.DTOs;

namespace Shop.Query.Seller.Invantories.GetById
{
    public class GetInventoryByIdQueryHandler : IBaseQueryHandler<GetInventoryByIdQuery, InventoryDTO>
    {
        private readonly DapperContext dapperContext;

        public GetInventoryByIdQueryHandler(DapperContext dapperContext)
        {
            this.dapperContext = dapperContext;
        }

        public async Task<InventoryDTO> Handle(GetInventoryByIdQuery request, CancellationToken cancellationToken)
        {
            using var connection = dapperContext.CreateConnetction();
            var sql = $"SELECT i.Id,i.SellerId, i.Price,i.Count,i.DiscountPercent,i.CreationDate " +
                $"s.ShopNmae," +
                $"p.Title as ProductImage, p.ProductImage " +
                $"FROM" +
                $" {dapperContext.Inventories} i " +
                $"INNER JOIN {dapperContext.sellers} ON i.SellerId= s.Id" +
                $"INNER JOIN {dapperContext.products} p ON i.ProductId = p.Id" +          
                $"WHERE id=@id";

            var res = await connection.QueryFirstOrDefaultAsync<InventoryDTO>(sql, new {id = request.InventoryId});
            return res;
        }
    }
}
