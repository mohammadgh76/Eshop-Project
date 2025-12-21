using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Query.Filters
{
    public class QueryFilter<TResponse, TPararm> : IBaseQuery<TResponse> 
        where TPararm : BaseFilterParam
        where TResponse : BaseFilter
    {
        public TPararm Filterparam{ get; set; }
        public QueryFilter(TPararm filterParam)
        {
            Filterparam = filterParam;
        }

    }

}
