using Common.Query;
using Dapper;
using Shop.Infrastructure.Persistent.Dapper;
using Shop.Query.User.UserSessionDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Query.User.GetUserActiveSession
{
    public class GetUserActiveSessionQuery : IBaseQuery<List<UserSessionDto>>
    {
        public long UserId { get; set; }

        public GetUserActiveSessionQuery(long userId)
        {
            UserId = userId;
        }
    }

    public class GetUserActiveSessionQueryHandler : IBaseQueryHandler<GetUserActiveSessionQuery, List<UserSessionDto>>
    {


        private readonly DapperContext _dapperContex;

        public GetUserActiveSessionQueryHandler(DapperContext dapperContex)
        {
            _dapperContex = dapperContex;
        }

        public async Task<List<UserSessionDto>> Handle(GetUserActiveSessionQuery request, CancellationToken cancellationToken)
        {
            using var sqlConnection = _dapperContex.CreateConnetction();

            const string sql = @"
                                    WITH RankedTokens AS
                                    (
                                        SELECT
                                            TokenFamilyId,
                                            Device,
                                            CreationDate,
                                            RefreshTokenExpireDate,
                                            IsConsumed,
                                            IsRevoked,
                                            ROW_NUMBER() OVER
                                            (
                                                PARTITION BY TokenFamilyId
                                                ORDER BY CreationDate DESC, Id DESC
                                            ) AS RowNumber,
                                            MIN(CreationDate) OVER (PARTITION BY TokenFamilyId) AS CreatedAt,
                                            MAX(CreationDate) OVER (PARTITION BY TokenFamilyId) AS LastActivityAt
                                        FROM [User].Tokens
                                        WHERE UserID = @UserId
                                    )
                                    SELECT
                                        TokenFamilyId,
                                        Device,
                                        CreatedAt,
                                        LastActivityAt,
                                        RefreshTokenExpireDate
                                    FROM RankedTokens
                                    WHERE RowNumber = 1
                                      AND IsConsumed = 0
                                      AND IsRevoked = 0
                                      AND RefreshTokenExpireDate > @Now
                                    ORDER BY LastActivityAt DESC;
                                    ";

            var sessions = await sqlConnection.QueryAsync<UserSessionDto>(new CommandDefinition(sql, new { request.UserId, Now = DateTime.Now }));

            return sessions.ToList();

        }
    }
}
