using Shop.Domain.SellerAgg.SellerDomainServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Application.Seller.Services
{
    public class ISellerDomainServices : ISellerDomainService
    {
        public bool CheckSellerInfoIsDuplicated(Domain.SellerAgg.Seller seller)
        {
            throw new NotImplementedException();
        }

        public bool CheckSellerNationalCodeIsDuplicated(string nationalCode)
        {
            throw new NotImplementedException();
        }
    }
}
