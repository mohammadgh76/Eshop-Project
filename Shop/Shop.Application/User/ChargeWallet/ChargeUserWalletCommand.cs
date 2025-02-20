using Common.Application;
using Shop.Domain.UserAgg.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Application.User.ChargeWallet
{
    public class ChargeUserWalletCommand : IBaseCommand
    {
        public ChargeUserWalletCommand(long userId, int price, string desciption, bool isFinally, WalletType type)
        {
            UserId = userId;
            Price = price;
            Desciption = desciption;
            IsFinally = isFinally;
            Type = type;
        }

        public long UserId { get; internal set; }
        public int Price { get; private set; }
        public string Desciption { get; private set; }
        public bool IsFinally { get; private set; }
        public WalletType Type { get; private set; }

    }

}
