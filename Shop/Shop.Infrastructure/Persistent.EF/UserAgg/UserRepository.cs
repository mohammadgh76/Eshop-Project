using Shop.Domain.UserAgg;
using Shop.Domain.UserAgg.UserRepo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Infrastructure.Persistent.EF.UserAgg
{
    public class UserRepository : BaseRepository<User>, IUserRepo
    {
        public UserRepository(ShopContext context) : base(context)
        {
        }
    }
}
