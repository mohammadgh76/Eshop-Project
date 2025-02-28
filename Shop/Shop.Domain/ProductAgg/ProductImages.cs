using Common.Domain;
using Common.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Domain.ProductAgg
{
    public class ProductImages : BaseEntity
    {
        private ProductImages()
        {
            
        }
        public ProductImages(long prpductId, string imagename, int sequence)
        {
            NullOrEmptyDomainDataException.CheckString(imagename,nameof(imagename));
            PrpductId = prpductId;
            Imagename = imagename;
            Sequence = sequence;
        }

        public long PrpductId { get;internal set; }
        public string Imagename { get; internal set; }
        public int Sequence { get; internal set; }

    }
}
