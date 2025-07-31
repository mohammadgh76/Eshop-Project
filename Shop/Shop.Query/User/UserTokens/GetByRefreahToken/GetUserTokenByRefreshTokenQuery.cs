using Common.Query;
using Shop.Infrastructure.Persistent.Dapper;
using Shop.Query.User.UserTokens.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Query.User.UserTokens.GetByRefreahToken
{
    public class GetUserTokenByRefreshTokenQuery : IBaseQuery<UserTokenDto>
    {
        public string HashRefreshToken { get; set; }

        public GetUserTokenByRefreshTokenQuery(string hashRefreshToken)
        {
            HashRefreshToken = hashRefreshToken;
        }
    }

    }

