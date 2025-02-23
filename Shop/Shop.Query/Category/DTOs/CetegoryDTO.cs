using Common.Domain.ValueObjects;
using Common.Query;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Query.Category.DTOs
{
    public class CetegoryDTO : BaseDTO
    {
        public string Title { get;  set; }
        public string Slug { get;  set; }
        public SeoData SeoData { get;  set; }
        public List<SubCetegoryDTO> CategoryChild { get; set; }
    }

    public class SubCetegoryDTO : BaseDTO
    {
        public string Title { get; set; }
        public string Slug { get; set; }
        public SeoData SeoData { get; set; }
        public List<SUBSubCetegoryDTO> SubCategoryChild { get; set; }
        public long? ParentId { get; set; }
    }

    public class SUBSubCetegoryDTO : BaseDTO
    {
        public string Title { get; set; }
        public string Slug { get; set; }
        public SeoData SeoData { get; set; }
        public long? ParentId { get; set; }

    }


}
