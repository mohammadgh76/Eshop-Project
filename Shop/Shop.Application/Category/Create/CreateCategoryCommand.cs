using Common.Application;
using Common.Domain.ValueObjects;
using Shop.Domain.CategoryAgg;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Application.Category.Create
{
    public record CreateCategoryCommand(string title, string slug, SeoData SeoData) : IBaseCommand<long>;
}
