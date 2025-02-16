using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Domain.Exceptions.SlugExcp
{
    public class SlugDuplictaedException : BaseDomainException
    {
        public SlugDuplictaedException() : base("Slug is duplicated") 
        {

        }

        public SlugDuplictaedException(string mesgg) : base(mesgg)
        {

        }
    }
}
