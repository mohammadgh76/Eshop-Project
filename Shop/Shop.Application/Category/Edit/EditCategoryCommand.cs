using Common.Application;
using Common.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Application.Category.Edit
{
    public record EditCategoryCommand(long Id , string title, string slug, SeoData SeoData) : IBaseCommand;


}
