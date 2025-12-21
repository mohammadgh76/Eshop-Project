using Common.Query;
using Dapper;
using Shop.Infrastructure.Persistent.Dapper;
using Shop.Query.User.Adress.DTOs;

namespace Shop.Query.User.Adress.GetAdressLists
{
    public class GetAdressesListHandler : IBaseQueryHandler<GetAdressesList, List<AdressDto>>
    {
        private readonly DapperContext dapperContext;

        public GetAdressesListHandler(DapperContext dapperContext)
        {
            this.dapperContext = dapperContext;
        }

        public async Task<List<AdressDto>> Handle(GetAdressesList request, CancellationToken cancellationToken)
        {
            var sql = $"SELECT * FROM {dapperContext.Adresses} WHERE UserId=@userId";
            var connection = dapperContext.CreateConnetction();
            var res = await connection.QueryAsync<AdressDto>(sql, new { userId = request.UserId});
           return  res.ToList();
        }
    }
}
