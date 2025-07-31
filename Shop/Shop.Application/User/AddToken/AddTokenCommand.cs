using Common.Application;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Application.User.AddToken
{
    public class AddTokenCommand : IBaseCommand
    {
        public AddTokenCommand(
            string jwtHashedToken, string jwtHashedTokenRefreshToken, 
            DateTime refreshTokenExpireDate, DateTime jwtTokenExpireDate, string device, long userID)
        {
            JwtHashedToken = jwtHashedToken;
            JwtHashedTokenRefreshToken = jwtHashedTokenRefreshToken;
            RefreshTokenExpireDate = refreshTokenExpireDate;
            JwtTokenExpireDate = jwtTokenExpireDate;
            Device = device;
            UserID = userID;
        }

        public string JwtHashedToken { get; set; }
        public string JwtHashedTokenRefreshToken { get; set; }
        public DateTime RefreshTokenExpireDate { get; set; }
        public DateTime JwtTokenExpireDate { get; set; }
        public string Device { get; set; }
        public long UserID { get; set; }
    }

}
