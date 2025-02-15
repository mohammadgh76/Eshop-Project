using Common.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Domain.ProductAgg
{
    public class Product : BaseEntity
    {
        private Product()
        {
            
        }
        public long ProductId { get; private set; }
    }
}
