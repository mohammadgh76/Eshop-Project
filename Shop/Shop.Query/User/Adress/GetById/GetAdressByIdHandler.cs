using Common.Query;
using Dapper;
using Shop.Infrastructure.Persistent.Dapper;
using Shop.Query.User.Adress.DTOs;

namespace Shop.Query.User.Adress.GetById
{
    public class GetAdressByIdHandler : IBaseQueryHandler<GetAdressById, AdressDto>
    {
        private readonly DapperContext dapperContext;

        public GetAdressByIdHandler(DapperContext dapperContext)
        {
            this.dapperContext = dapperContext;
        }

        public async Task<AdressDto> Handle(GetAdressById request, CancellationToken cancellationToken)
        {
            var sql = $"SELECT TOP 1 * FROM {dapperContext.Adresses} WHERE id=@id";
            var connection = dapperContext.CreateConnetction();

            var res = await connection.QueryFirstOrDefaultAsync<AdressDto>(sql, new { id = request.AdressId });

            return res;
        }
    }
}
