using Shop.Domain.UserAgg.Enums;
using Shop.Domain.UserAgg;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Common.Application;

namespace Shop.Application.User.Edit
{
    public class EditUserCommand : IBaseCommand
    {
        public long UserId { get; private set; }
        public IFormFile userAvatar { get; private set; }
        public string Name { get; private set; }
        public string Family { get; private set; }
        public string PhoneNumber { get; private set; }
        public string Email { get; private set; }
        public string Password { get; private set; }
        public Gender Gender { get; private set; }
        public List<UserRole> Roles { get; private set; }
    }
}
