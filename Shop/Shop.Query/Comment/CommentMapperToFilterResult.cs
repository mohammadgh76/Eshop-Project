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

        public static CommentDTO MapFilterComment(this Domain.CommentAgg.Comment comment)
        {
            if (comment == null)
                return null;
            return new CommentDTO()
            {
                Id = comment.Id,
                DateTime = comment.CreationDate,
                Staus = comment.Staus,
                UserId = comment.UserId,
                ProductId = comment.ProductId,
                Text = comment.Text,

            };
        }
    }
}
