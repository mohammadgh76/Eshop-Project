using Common.Application;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Application.User.DeleteAddress
{
    public class DeleteAdressCommand : IBaseCommand
    {
        public DeleteAdressCommand(long userId, long adrresId)
        {
            UserId = userId;
            AdrresId = adrresId;
        }

        public long UserId { get;private set; }
        public long AdrresId { get; private set; }

    }
}
