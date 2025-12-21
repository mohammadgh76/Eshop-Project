using Common.Application;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Application.User.SetActiveAdress
{
    public class SetActiveAdressCommand : IBaseCommand
    {
        public SetActiveAdressCommand(long userId, long adressId)
        {
            UserId = userId;
            this.adressId = adressId;
        }

        public long UserId { get; private set; }
        public long adressId { get; private set; }
    }
}
