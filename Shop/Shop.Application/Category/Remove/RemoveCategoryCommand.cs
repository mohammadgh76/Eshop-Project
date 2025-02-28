using Common.Application;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Application.Category.Remove
{
    public class RemoveCategoryCommand : IBaseCommand
    {
        public long CategoryId { get; set; }

        public RemoveCategoryCommand(long categoryId)
        {
            CategoryId = categoryId;
        }
    }
}
