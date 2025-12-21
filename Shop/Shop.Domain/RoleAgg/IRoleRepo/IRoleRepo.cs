using Shop.Domain.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Domain.RoleAgg.IRoleRepo
{
    public interface IRoleRepo: IBaseRepository<Role>
    {
        Task DeleteRole(Role role); 
    }
}
