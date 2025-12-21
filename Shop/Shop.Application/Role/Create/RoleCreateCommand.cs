using Common.Application;
using Shop.Domain.RoleAgg;
using Shop.Domain.RoleAgg.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Application.Role.Create
{
    public class RoleCreateCommand : IBaseCommand
    {
        public RoleCreateCommand(string title, List<Permission> permissions)
        {
            Title = title;
            Permissions = permissions;
        }

        public RoleCreateCommand()
        {
            
        }
        public string Title { get; set; }
        public List<Permission> Permissions { get; set; }
    }
}
