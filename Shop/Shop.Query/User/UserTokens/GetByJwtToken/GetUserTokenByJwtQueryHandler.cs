using Common.Query;
using Dapper;
using Shop.Infrastructure.Persistent.Dapper;
using Shop.Query.User.UserTokens.DTOs;

namespace Shop.Query.User.UserTokens.GetByJwtToken
{
    public class GetUserTokenByJwtQueryHandler : IBaseQueryHandler<GetUserTokenByJwtQuery, UserTokenDto>
    {
        private readonly DapperContext dapperContext;

        public GetUserTokenByJwtQueryHandler(DapperContext dapperContext)
        {
            this.dapperContext = dapperContext;
        }

        public async Task<UserTokenDto> Handle(GetUserTokenByJwtQuery request, CancellationToken cancellationToken)
        {
            var sql = $"SELECT TOP 1 * FROM {dapperContext.Tokens} WHERE JwtHashedToken = @hashjwtToken";
            var connection = dapperContext.CreateConnetction();
            var result = await connection.QueryFirstOrDefaultAsync<UserTokenDto>(sql, new { hashjwtToken = request.HashJwtToken });

            return result;
        }
    }
}
