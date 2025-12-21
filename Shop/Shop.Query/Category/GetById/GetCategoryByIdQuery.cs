using Common.Query;
using Shop.Query.Category.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Query.Category.GetById
{
    public class GetCategoryByIdQuery : IBaseQuery<CetegoryDTO> 
    {
        public long CategoryId { get; set; }

        public GetCategoryByIdQuery(long categoryId)
        {
            CategoryId = categoryId;
        }
    }
}
