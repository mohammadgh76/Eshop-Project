using Shop.Domain.RoleAgg;
using Shop.Domain.RoleAgg.IRoleRepo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Infrastructure.Persistent.EF.RoleAgg
{
    public class RoleRepository : BaseRepository<Role>, IRoleRepo
    {
        public RoleRepository(ShopContext context) : base(context)
        {

        }

        public async Task DeleteRole(Role role)
        {
            Context.Roles.Remove(role);
        }
    }
}
