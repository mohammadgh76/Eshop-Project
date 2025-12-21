using Common.Application;
using Common.Domain.ValueObjects;
using Shop.Application.Category.Edit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Application.Category.AddChild
{
    public record AddChildCategoryCommand(long ParentId, string title, string slug, SeoData SeoData) : IBaseCommand<long>;
}