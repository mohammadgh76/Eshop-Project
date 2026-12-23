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
        public long UserID { get; set; }
        public Guid TokenFamilyId { get; private set; }
        public bool IsConsumed { get; private set; }
        public bool IsRevoked { get; private set; }
        public long? ReplacedByTokenId { get; private set; }
        public byte[] RowVersion { get; private set; } = Array.Empty<byte>();
        public UserToken(
            string jwtHashedToken, string jwtHashedTokenRefreshToken,
            DateTime refreshTokenExpireDate, DateTime jwtTokenExpireDate, string device)
        {
            JwtHashedToken = jwtHashedToken;
            JwtHashedTokenRefreshToken = jwtHashedTokenRefreshToken;
            RefreshTokenExpireDate = refreshTokenExpireDate;
            JwtTokenExpireDate = jwtTokenExpireDate;
            Device = device;
            TokenFamilyId = Guid.NewGuid();
            IsConsumed = false;
            IsRevoked = false;
            // Guard(jwtHashedToken, jwtHashedTokenRefreshToken, refreshTokenExpireDate, jwtTokenExpireDate);
        }



        public UserToken CreateRotated(
                string jwtHashedToken, 
                string jwtHashedTokenRefreshToken,
                DateTime refreshTokenExpireDate, 
                DateTime jwtTokenExpireDate, 
                string device)
        {
            var token =  new UserToken(
             jwtHashedToken,  jwtHashedTokenRefreshToken,
             refreshTokenExpireDate,  jwtTokenExpireDate,  device);

            token.SetFamily(this.TokenFamilyId);

            return token;
            // Guard(jwtHashedToken, jwtHashedTokenRefreshToken, refreshTokenExpireDate, jwtTokenExpireDate);
        }
        public void MarkConsumed()
        {
            if (IsConsumed || IsRevoked)
                throw new InvalidDomainDataException("Refresh token is no longer active.");

            IsConsumed = true;
        }

        public void Revoke()
        {
            IsRevoked = true;
        }

        internal void SetFamily(Guid familyId)
        {
            TokenFamilyId = familyId;
        }

        private void Guard(
            string jwtHashedToken, string jwtHashedTokenRefreshToken,
            DateTime refreshTokenExpireDate, DateTime jwtTokenExpireDate)
        {
            NullOrEmptyDomainDataException.CheckString(jwtHashedToken, nameOfField: nameof(jwtHashedToken));
            NullOrEmptyDomainDataException.CheckString(jwtHashedTokenRefreshToken, nameOfField: nameof(jwtHashedTokenRefreshToken));
            if (jwtTokenExpireDate < DateTime.Now)
            {
                throw new InvalidDomainDataException("");
            }

            if (refreshTokenExpireDate < jwtTokenExpireDate)
            {
                throw new InvalidDomainDataException("");
            }

        }

    }
}
