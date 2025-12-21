using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Domain.SellerAgg.SellerDomainServices
{
    public interface ISellerDomainService
    {
        bool CheckSellerInfoIsDuplicated(Seller seller);

        bool CheckSellerNationalCodeIsDuplicated(string nationalCode);
    }
}
