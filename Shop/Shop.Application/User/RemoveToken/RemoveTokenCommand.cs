using Common.Application;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Application.User.RemoveToken
{
    public class RemoveTokenCommand : IBaseCommand<string>
    {
        public RemoveTokenCommand(long userId, long tokenId)
        {
            UserId = userId;
            TokenId = tokenId;
        }

        public long UserId { get; set; }
        public long TokenId { get; set; }

    }
}
