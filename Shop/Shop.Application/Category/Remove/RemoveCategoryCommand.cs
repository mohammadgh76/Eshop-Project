using Common.Application;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Application.Category.Remove
{
    public record RemoveCategoryCommand(long Id) : IBaseCommand
    {
        //public long Id { get; set; }
    }
}
