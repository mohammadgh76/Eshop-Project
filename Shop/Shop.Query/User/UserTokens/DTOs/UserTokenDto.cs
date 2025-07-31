using Common.Query;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Query.User.UserTokens.DTOs
{
    public class UserTokenDto : BaseDTO
    {
        public string JwtHashedToken { get; set; }
        public string JwtHashedTokenRefreshToken { get; set; }
        public DateTime RefreshTokenExpireDate { get; set; }
        public DateTime JwtTokenExpireDate { get; set; }
        public string Device { get; set; }
        public long UserID { get; set; }
    }
}
