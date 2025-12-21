using Shop.Domain.UserAgg.Services;
using Shop.Domain.UserAgg.UserRepo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Application.User.Services
{
    public class DomainUserServices : IDomainUserService
    {
        private readonly IUserRepo userRepo;

        public DomainUserServices(IUserRepo userRepo)
        {
            this.userRepo = userRepo;
        }

        public bool IsEmailExist(string email)
        {
            return userRepo.Exists(s=> s.Email == email);
        }

        public bool PhoneNumberIsExist(string phoneNumber)
        {
            return userRepo.Exists(s => s.PhoneNumber == phoneNumber);
        }
    }
}
