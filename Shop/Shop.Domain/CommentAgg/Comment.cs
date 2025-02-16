using Common.Domain;
using Common.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Domain.CommentAgg
{
    public class Comment: AggregateRoot
    {
        public Comment(long userId, long productId, CommentStaus staus, string text)
        {
            NullOrEmptyDomainDataException.CheckString(text, nameof(text));
            UserId = userId;
            ProductId = productId;
            Staus = staus;
            Text = text;
        }

        public long UserId { get; set; }
        public long ProductId { get; set; }
        public CommentStaus Staus { get; set; }
        public string Text { get; set; }
        public DateTime LastCommentUpdate { get; set; }



        public void EditComment(string text)
        {
            NullOrEmptyDomainDataException.CheckString(text, nameof(text));
            Text = text;
            LastCommentUpdate = DateTime.Now;
        }

        public void ChangeStatus(CommentStaus newstaus)
        {
            Staus = newstaus;
            LastCommentUpdate = DateTime.Now;

        }
    }

    public enum CommentStaus
    {
        Pendding,
        Accepted,
        Rejected,
    }
}
