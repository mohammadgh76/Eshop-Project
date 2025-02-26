using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Domain.CategoryAgg.CategoryDomainServices
{
    public interface ICategoryDomainServices
    {
        Task<bool> SlugIsExist(string slug);
    }
}
