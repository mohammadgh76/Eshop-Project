using Shop.Domain.UserAgg.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Application.User.Services
{
    public class DomainUserServices : IDomainUserService
    {
        public bool IsEmailExist(string email)
        {
            throw new NotImplementedException();
        }

        public bool PhoneNumberIsExist(string phoneNumber)
        {
            throw new NotImplementedException();
        }
    }
}
