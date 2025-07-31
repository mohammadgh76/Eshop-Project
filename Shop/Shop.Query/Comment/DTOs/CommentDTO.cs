using Common.Query;
using Common.Query.Filters;
using Shop.Domain.CommentAgg;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Query.Comment.DTOs
{
    public class CommentDTO : BaseDTO
    {
        public long UserId { get; set; }
        public long ProductId { get; set; }
        public string Text { get; set; }
        public string ProductTilte { get; set; }
        public string UserFullName { get; set; }
        public CommentStaus Staus { get; set; }

    }

    public class CommentFilterParam : BaseFilterParam
    {
        public long  ProductId { get; set; }
        public long? UserId { get; set; }
        public DateTime StartDate { get; set; } 
        public DateTime EndDate { get; set; } 
        public CommentStaus CommentStaus { get; set; }

    }
    public class CommentFilterResult : BaseFilter<CommentDTO, CommentFilterParam>
    {
        
    }
}
