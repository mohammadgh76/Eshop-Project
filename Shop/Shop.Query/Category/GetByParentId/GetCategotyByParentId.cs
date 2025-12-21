using Common.Query;
using Shop.Query.Category.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Query.Category.GetByParentId
{
    public class GetCategotyByParentId : IBaseQuery<List<SubCetegoryDTO>>
    {
        public long ParentId { get; set; }

        public GetCategotyByParentId(long parentId)
        {
            ParentId = parentId;
        }
    }
}
