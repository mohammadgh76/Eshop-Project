using Shop.Domain.CategoryAgg.CategoryDomainServices;
using Shop.Domain.ProductAgg.ProductRepo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Application.Category.Services
{
    public class CategoryDomainServices : ICategoryDomainServices
    {
        private readonly IProductRepo productRepo;

        public CategoryDomainServices(IProductRepo productRepo)
        {
            this.productRepo = productRepo;
        }

        public async Task<bool> SlugIsExist(string slug)
        {
           return await productRepo.ExistsAsync(a => a.Slug == slug);
        }
    }
}
