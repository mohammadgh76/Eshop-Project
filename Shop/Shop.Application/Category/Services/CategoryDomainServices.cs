using Shop.Domain.CategoryAgg.CategoryDomainServices;
using Shop.Domain.CategoryAgg.CategoryRepo;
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
        private readonly ICategoryRepository categoryRepo;

        public CategoryDomainServices(ICategoryRepository categoryRepo)
        {
            this.categoryRepo = categoryRepo;
        }

        public bool SlugIsExist(string slug)
        {
           return categoryRepo.Exists(a => a.Slug == slug);
        }
    }
}
