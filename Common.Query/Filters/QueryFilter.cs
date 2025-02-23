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
        public TPararm Filterparam;
        public QueryFilter(TPararm Filterparam)
        {
            Filterparam = Filterparam;
        }

    }

}
