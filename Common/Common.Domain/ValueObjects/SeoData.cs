using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Domain.ValueObjects
{
    public class SeoData : ValueObject
    {

        private SeoData()
        {
            
        }

        public static SeoData CreateSeoData()
        {
            return new SeoData();
        }
        public SeoData(
            string metaData, string metaDescription, 
            string metaKeyWords, string schema, 
            string indexPage, string canonical)
        {
            MetaData = metaData;
            MetaDescription = metaDescription;
            MetaKeyWords = metaKeyWords;
            Schema = schema;
            IndexPage = indexPage;
            Canonical = canonical;
        }

        public string MetaData { get; private set; }
        public string MetaDescription { get; private set; }
        public string MetaKeyWords { get; private set; }
        public string Schema { get; private set; }
        public string IndexPage { get; private set; }
        public string Canonical { get; private set; }


    }
}
