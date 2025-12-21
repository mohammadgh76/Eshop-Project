using Common.Domain;
using Common.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Domain.UserAgg
{
    public class UserToken : BaseEntity
    {
        public string JwtHashedToken { get; set; }
        public string JwtHashedTokenRefreshToken { get; set; }
        public DateTime RefreshTokenExpireDate { get; set; }
        public DateTime JwtTokenExpireDate { get; set; }
        public string Device { get; set; }
        public long  UserID { get; set; }
        public UserToken(
            string jwtHashedToken, string jwtHashedTokenRefreshToken, 
            DateTime refreshTokenExpireDate, DateTime jwtTokenExpireDate, string device)
        {
            JwtHashedToken = jwtHashedToken;
            JwtHashedTokenRefreshToken = jwtHashedTokenRefreshToken;
            RefreshTokenExpireDate = refreshTokenExpireDate;
            JwtTokenExpireDate = jwtTokenExpireDate;
            Device = device;
           // Guard(jwtHashedToken, jwtHashedTokenRefreshToken, refreshTokenExpireDate, jwtTokenExpireDate);
        }

        private void Guard(
            string jwtHashedToken, string jwtHashedTokenRefreshToken, 
            DateTime refreshTokenExpireDate, DateTime jwtTokenExpireDate)
        {
            NullOrEmptyDomainDataException.CheckString(jwtHashedToken, nameOfField: nameof(jwtHashedToken));
            NullOrEmptyDomainDataException.CheckString(jwtHashedTokenRefreshToken, nameOfField: nameof(jwtHashedTokenRefreshToken));
            if (jwtTokenExpireDate < DateTime.Now)
            {
               throw new  InvalidDomainDataException("");
            }

            if (refreshTokenExpireDate < jwtTokenExpireDate)
            {
                throw new InvalidDomainDataException("");
            }

        }

    }
}
