using Common.Query;
using Shop.Query.User.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Query.User.GetByPhonnember
{
    public class GetUserByPhoneNumberQuery : IBaseQuery<UserDTO>
    {
        public string PhoneNumber { get; set; }

        public GetUserByPhoneNumberQuery(string phoneNumber)
        {
            PhoneNumber = phoneNumber;
        }
    }
}
