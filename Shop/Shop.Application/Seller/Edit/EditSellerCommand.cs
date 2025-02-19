using Common.Application;
using Shop.Domain.SellerAgg;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Application.Seller.Edit
{
    public class EditSellerCommand : IBaseCommand
    {
        public EditSellerCommand(long id, string shopName, string nationalCode, SellerStatus sellerStatus)
        {
            Id = id;
            ShopName = shopName;
            NationalCode = nationalCode;
            this.sellerStatus = sellerStatus;
        }

        public long Id { get; private set; }
        public string ShopName { get; private set; }
        public string NationalCode { get; private set; }
        public SellerStatus sellerStatus { get; private set; }
    }
}
