using Common.Application;
using MediatR;
using Shop.Application.Comment.ChangStatus;
using Shop.Application.Comment.Create;
using Shop.Application.Comment.Delete;
using Shop.Application.Comment.Edit;
using Shop.Query.Comment.DTOs;
using Shop.Query.Comment.GetByFilter;
using Shop.Query.Comment.GetById;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace Shop.Presentation.Facade.Comment
{
    internal class CommentFacade : ICommentFacade
    {
        private readonly IMediator mediatR;

        public CommentFacade(IMediator mediatR)
        {
            this.mediatR = mediatR;
        }

        public Task<OperationResult> ChangeStatus(ChangStatusCommentCommand command)
        {
            return mediatR.Send(command);
        }

        public Task<OperationResult> Create(CreatCommentCommand command)
        {
            return mediatR.Send(command);
        }

        public Task<OperationResult> DeleteComment(long commentId)
        {
            return mediatR.Send(new DeleteCommentCommand(commentId));
        }

        public Task<OperationResult> Edit(EditCommentCommand command)
        {
            return mediatR.Send(command);
        }

        public Task<CommentFilterResult> GetByFilter(CommentFilterParam param)
        {
            return mediatR.Send(new GetCommentByFilterQuery(param));

        }

        public Task<CommentDTO> GetById(long id)
        {
            return mediatR.Send(new GetCommentByIdQuery(id));

        }
    }
}
