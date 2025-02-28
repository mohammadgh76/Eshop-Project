using Microsoft.EntityFrameworkCore;
using Shop.Domain.CategoryAgg;
using Shop.Domain.CategoryAgg.CategoryRepo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Infrastructure.Persistent.EF.CategoryAgg
{
    public class CategoryRepository : BaseRepository<Category>, ICategoryRepository
    {
        public CategoryRepository(ShopContext context) : base(context)
        {
            
        }

        public async Task<bool> Remove(long id)
        {
            var res = await Context.Categories.Include(a=> a.CategoryChild).ThenInclude(a=> a.CategoryChild)
                                                   .FirstOrDefaultAsync(a => a.Id == id);
            if (res == null)
                return false;

            var IsExistsProduct = await Context.Products
                                        .AnyAsync(
                                                    a => a.CategoryId == id
                                                    || a.SubCategoryId == id 
                                                    || a.SubSubCategoryId == id
                                                );
            if (IsExistsProduct)
            {
                return false;
            }

            if (res.CategoryChild.Any(a => a.CategoryChild.Any()))
            {
                Context.RemoveRange(res.CategoryChild.SelectMany(s => s.CategoryChild));
            }

            Context.RemoveRange(res.CategoryChild);
            Context.Remove(res);
            Context.SaveChanges();
            return true;
        }

        //public void SaveCahnges()
        //{
        //    Context.SaveChanges();
        //}

        //void ICategoryRepository.AddCategory(Category category)
        //{
        //    Context.Add(category);
        //}
    }
}
