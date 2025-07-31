using Common.Query;
using Shop.Query.User.UserTokens.DTOs;
using Shop.Query.User.UserTokens.GetByRefreahToken;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Query.User.UserTokens.GetByJwtToken
{
    public class GetUserTokenByJwtQuery : IBaseQuery<UserTokenDto>
    {
        public string HashJwtToken { get; set; }

        public GetUserTokenByJwtQuery(string hashjwtToken)
        {
            HashJwtToken = hashjwtToken;
        }
    }
}
