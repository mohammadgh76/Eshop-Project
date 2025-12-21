using Shop.Domain.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Domain.CategoryAgg.CategoryRepo
{
    public interface ICategoryRepository : IBaseRepository<Category>
    {
        Task<bool> Remove(long id);

        //void AddCategory(Category category);
        //void SaveCahnges();

    }
}
