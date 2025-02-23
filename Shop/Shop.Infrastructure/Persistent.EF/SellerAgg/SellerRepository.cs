using Dapper;
using Shop.Domain.SellerAgg;
using Shop.Domain.SellerAgg.SellerRepo;
using Shop.Infrastructure.Persistent.Dapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Infrastructure.Persistent.EF.SellerAgg
{
    public class SellerRepository : BaseRepository<Seller>, ISellerRepo
    {
        private readonly DapperContext dapperContext;
        public SellerRepository(ShopContext context, DapperContext dapperContext) : base(context)
        {
            this.dapperContext = dapperContext;
        }

        public async Task<InventoryDtoDomain> GetInventoryById(long id)
        {
            using var connection = dapperContext.CreateConnetction();

            var sql = $"SELECT * FROM {dapperContext.Inventories} WHERE id=@id";

            var result = await connection.QueryFirstAsync<InventoryDtoDomain>(sql, new{ id = id});

            return result;
        }
    }
}
