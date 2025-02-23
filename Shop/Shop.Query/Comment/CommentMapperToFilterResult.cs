using Shop.Domain.CommentAgg;
using Shop.Query.Comment.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Query.Comment
{
    public static class CommentMapperToFilterResult
    {
        public static CommentDTO Map(this Domain.CommentAgg.Comment comment)
        {
            return new CommentDTO()
            {
                Id = comment.Id,
                ProductId = comment.ProductId,
                UserId = comment.UserId,
                Staus = comment.Staus,
                Text = comment.Text,
                DateTime = comment.CreationDate,
            };
        }
    }
}
