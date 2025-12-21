using Common.Application;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Application.User.Register
{
    public class UserRegisterCommand : IBaseCommand
    {
        public UserRegisterCommand(string phonnumber, string password, string email)
        {
            this.phonnumber = phonnumber;
            this.password = password;
            this.email = email;
        }

        public string phonnumber { get;private set; }
        public string email { get; private set; }
        public string password { get;private set; }

    }
}
