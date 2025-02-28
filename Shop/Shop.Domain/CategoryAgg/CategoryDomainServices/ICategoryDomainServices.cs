using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Domain.CategoryAgg.CategoryDomainServices
{
    public interface ICategoryDomainServices
    {
        bool SlugIsExist(string slug);
    }
}
