using Common.Query;
using Shop.Query.Role.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Query.Role.GetById
{
    public class GetRoleById : IBaseQuery<RoleDTO>
    {
        public long RoleId { get; set; }

        public GetRoleById(long roleId)
        {
            RoleId = roleId;
        }
    }
}
