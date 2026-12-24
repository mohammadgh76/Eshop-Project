using Common.Domain;
using Common.Domain.Exceptions;
using Shop.Domain.UserAgg.Enums;
using Shop.Domain.UserAgg.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Domain.UserAgg
{
    public class User : AggregateRoot
    {
        private User()
        {

        }
        public User(string name, string family, string phoneNumber, string email,
            string password, Gender gender, IDomainUserService domainService)
        {
            Guard(phoneNumber, email, domainService);

            Name = name;
            Family = family;
            PhoneNumber = phoneNumber;
            Email = email;
            Password = password;
            Gender = gender;
            AvatarName = "avatar.png";
            IsActive = true;
            Roles = new List<UserRole>();
            Wallets = new List<Wallet>();
            Addresses = new List<UserAddress>();
            Tokens = new List<UserToken>();



        }

        public string Name { get; private set; } = "";
        public string Family { get; private set; } = "";
        public string PhoneNumber { get; private set; }
        public string Email { get; private set; }
        public string Password { get; private set; }
        public string AvatarName { get; private set; }
        public bool IsActive { get; private set; }
        public List<UserRole> Roles { get; private set; }
        public Gender Gender { get; private set; } = Gender.None;
        public List<UserToken> Tokens { get; private set; }
        public List<Wallet> Wallets { get; private set; }
        public List<UserAddress> Addresses { get; private set; }

        public void Edit(string name, string family, string phoneNumber, string email,
            Gender gender, IDomainUserService domainService)
        {
            Guard(phoneNumber, email, domainService);
            Name = name;
            Family = family;
            PhoneNumber = phoneNumber;
            Email = email;
            Gender = gender;
            IsActive = true;
        }

        public static User RegisterUser(string email, string phoneNumber, string password, IDomainUserService domainService)
        {
            return new User("", "", phoneNumber, email, password, Gender.None, domainService);
        }

        public void AddAddress(UserAddress address)
        {
            address.UserId = Id;
            Addresses.Add(address);
        }

        public void DeleteAddress(long addressId)
        {
            var oldAddress = Addresses.FirstOrDefault(f => f.Id == addressId);
            if (oldAddress == null)
                throw new NullOrEmptyDomainDataException("Address Not found");

            Addresses.Remove(oldAddress);
        }

        public void EditAddress(UserAddress address, long addressId)
        {
            var oldAddress = Addresses.Find(a => a.Id == addressId);
            if (oldAddress == null)
                throw new NullOrEmptyDomainDataException("Address Not found");

            oldAddress.Edit(address.Shire, address.City, address.PostalCode, address.PostalAddress, address.PhoneNumber, address.Name,
                address.Family, address.NationalCode);
        }

        public void ChargeWallet(Wallet wallet)
        {
            wallet.UserId = Id;
            Wallets.Add(wallet);
        }

        public void SetActiveAddresses(long userId, long adressId)
        {
            var adressLists = Addresses.Where(a => a.UserId == userId);
            foreach (var address in adressLists)
            {
                address.SetDeactive();
            }
            var currentAdress = adressLists.FirstOrDefault(a => a.Id == adressId);
            currentAdress.SetActive();

        }

        public void SetRoles(List<UserRole> roles)
        {
            roles.ForEach(f => f.UserId = Id);
            Roles.Clear();
            Roles.AddRange(roles);
        }

        public void SetAvatarName(string imgName)
        {
            if (string.IsNullOrWhiteSpace(imgName))
            {
                AvatarName = "avatar.png";
            }
            AvatarName = imgName;
        }
        public void Guard(string phoneNumber, string email, IDomainUserService domainService)
        {
            NullOrEmptyDomainDataException.CheckString(phoneNumber, nameof(phoneNumber));
            NullOrEmptyDomainDataException.CheckString(email, nameof(email));

            if (phoneNumber.Length != 11)
                throw new InvalidDomainDataException("شماره موبایل نامعتبر است");

            if (email.IsValidEmail() == false)
                throw new InvalidDomainDataException(" ایمیل  نامعتبر است");

            if (phoneNumber != PhoneNumber)
                if (domainService.PhoneNumberIsExist(phoneNumber))
                    throw new InvalidDomainDataException("شماره موبایل تکراری است");

            if (email != Email)
                if (domainService.IsEmailExist(email))
                    throw new InvalidDomainDataException("ایمیل تکراری است");
        }

        public void AddToken(string jwtHashedToken, string jwtHashedTokenRefreshToken,
            DateTime refreshTokenExpireDate, DateTime jwtTokenExpireDate, string device)
        {
            var ActiveTokens = Tokens.Count(a => a.RefreshTokenExpireDate > DateTime.UtcNow);
            if (ActiveTokens > 3)
            {
                throw new InvalidDomainDataException($"شما {ActiveTokens} دستگاه فعال در وب سایت دارید.");
            }
            var userToken = new UserToken(jwtHashedToken, jwtHashedTokenRefreshToken,
             refreshTokenExpireDate, jwtTokenExpireDate, device);
            userToken.UserID = Id;
            Tokens.Add(userToken);
        }

        //public void RemoveToken(long id)
        //{
        //    var res = Tokens.FirstOrDefault(a => a.Id == id);
        //    if (res != null)
        //    {
        //        throw new InvalidDomainDataException();
        //    }
        //    Tokens.Remove(res);

        //}

        public void ReplaceToken(
            long currentTokenId,
            string newJwtHash,
            string newRefreshHash,
            DateTime refreshExpiresAt,
            DateTime accessExpiresAt,
            string device)
        {
            var current = Tokens.FirstOrDefault(t => t.Id == currentTokenId);
            if (current == null || current.IsConsumed || current.IsRevoked)
                throw new InvalidDomainDataException("Refresh token is no longer active.");

            var replacement = new UserToken(newJwtHash, newRefreshHash,
                refreshExpiresAt, accessExpiresAt, device)
            { UserID = Id };
            replacement.SetFamily(current.TokenFamilyId);
            Tokens.Add(replacement);
            current.MarkConsumed();
        }

        public void RevokeTokenFamily(Guid familyId)
        {
            var familyTokens = Tokens.Where(t => t.TokenFamilyId == familyId).ToList();
            foreach (var token in familyTokens)
                token.Revoke();
        }

        public void RevokeTokenFamilyForToken(long tokenId)
        {
            var token = Tokens.FirstOrDefault(t => t.Id == tokenId);
            if (token == null)
                throw new InvalidDomainDataException("Refresh token was not found.");

            RevokeTokenFamily(token.TokenFamilyId);
        }
        public void RevokeAllTokenFamilies()
        {
            foreach (var token in Tokens)
                token.Revoke();
        }

        public string RemoveToken(long tokenId)
        {
            var token = Tokens.FirstOrDefault(f => f.Id == tokenId);
            if (token == null)
                throw new InvalidDomainDataException("invalid TokenId");

            Tokens.Remove(token);
            return token.JwtHashedToken;
        }

        public void ChangePassword(string newPassword)
        {
            NullOrEmptyDomainDataException.CheckString(newPassword, nameof(newPassword));
            Password = newPassword;
        }
    }
}