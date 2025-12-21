using Shop.Domain.SellerAgg.SellerDomainServices;
using Shop.Domain.SellerAgg.SellerRepo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Application.Seller.Services
{
    public class ISellerDomainServices : ISellerDomainService
    {
        private readonly ISellerRepo  sellerRepo;

        public ISellerDomainServices(ISellerRepo sellerRepo)
        {
            this.sellerRepo = sellerRepo;
        }

        public bool CheckSellerInfoIsDuplicated(Domain.SellerAgg.Seller seller)
        {
            var duplicatedSeller = sellerRepo.Exists(s => s.NationalCode == seller.NationalCode || s.UserId == seller.UserId);

            return duplicatedSeller;
        }

        public bool CheckSellerNationalCodeIsDuplicated(string nationalCode)
        {
            return sellerRepo.Exists(a=> a.NationalCode == nationalCode);
        }
    }
}
