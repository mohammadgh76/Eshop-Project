using Common.Application;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Application.Seller.Create
{
    public class CreateSellerCommand : IBaseCommand
    {

        public long UserId { get;  set; }
        public string ShopName { get;  set; }
        public string NationalCode { get;  set; }
    }
}
