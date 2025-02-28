using Shop.Domain.ProductAgg.ProductRepo;
using Shop.Domain.ProductAgg.ProductServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Application.Product.Services
{
    public class ProductDomainServices : IProductDomainService
    {
        private readonly IProductRepo productRepo;

        public ProductDomainServices(IProductRepo productRepo)
        {
            this.productRepo = productRepo;
        }

        public bool IsSlugExist(string slug)
        {
            return productRepo.Exists(a=> a.Slug == slug);  
        }
    }
}
