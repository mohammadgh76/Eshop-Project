using Common.Query;
using Shop.Domain.RoleAgg;
using Shop.Domain.RoleAgg.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Query.Role.DTOs
{
    public class RoleDTO : BaseDTO
    {
        public string Title { get; set; }
        public List<Permission> Permissions { get; set; }
    }
   
}
