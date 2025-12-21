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
            //var sql = $"SELECT i.Id,i.SellerId, i.Price,i.Count,i.DiscountPercent,i.CreationDate " +
            //    $"s.ShopName," +
            //    $"p.Title as ProductImage, p.ProductImage " +
            //    $"FROM" +
            //    $" {dapperContext.Inventories} i " +
            //    $"INNER JOIN {dapperContext.sellers} ON i.SellerId= s.Id" +
            //    $"INNER JOIN {dapperContext.products} p ON i.ProductId = p.Id" +          
            //    $"WHERE id=@id";

            var sql = @$"SELECT i.Id, i.SellerId , i.ProductId ,i.Count , i.Price, i.DiscountPercent , s.ShopName ,
                        p.Title as ProductTitle,p.ImageName as ProductImage
            FROM 
            {dapperContext.Inventories} i inner join {dapperContext.sellers} s on i.SellerId=s.Id  
            inner join {dapperContext.products} p on i.ProductId=p.Id WHERE i.id = @inventoryId";


            var res = await connection.QueryFirstOrDefaultAsync<InventoryDTO>(sql, new { inventoryId = request.InventoryId});
            return res;
        }
    }
}
