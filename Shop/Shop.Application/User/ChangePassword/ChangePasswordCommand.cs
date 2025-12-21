using Common.Application;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Intrinsics.Arm;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Application.User.ChangePassword
{
    public class ChangePasswordCommand : IBaseCommand
    {
        public ChangePasswordCommand(string password, string currentPassword, long userId)
        {
            Password = password;
            CurrentPassword = currentPassword;
            UserId = userId;
        }

        public string Password { get; set; }
        public string CurrentPassword { get; set; }
        public long UserId { get; set; }

    }

}
