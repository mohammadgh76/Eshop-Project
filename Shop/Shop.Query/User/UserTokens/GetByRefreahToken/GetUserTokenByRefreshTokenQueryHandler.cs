using Common.Query;
using Dapper;
using Shop.Infrastructure.Persistent.Dapper;
using Shop.Query.User.UserTokens.DTOs;

namespace Shop.Query.User.UserTokens.GetByRefreahToken
{
    public class GetUserTokenByRefreshTokenQueryHandler : IBaseQueryHandler<GetUserTokenByRefreshTokenQuery, UserTokenDto>
    {
        private readonly DapperContext dapperContext;

        public GetUserTokenByRefreshTokenQueryHandler(DapperContext dapperContext)
        {
            this.dapperContext = dapperContext;
        }

        public async Task<UserTokenDto> Handle(GetUserTokenByRefreshTokenQuery request, CancellationToken cancellationToken)
        {
            var sql = $"SELECT TOP 1 * FROM {dapperContext.Tokens} WHERE JwtHashedTokenRefreshToken = @hashRefreshToken";
            var connection = dapperContext.CreateConnetction();
            var result = await connection.QueryFirstOrDefaultAsync<UserTokenDto>(sql, new { hashRefreshToken = request.HashRefreshToken });

            return result;
        }
    }
}
