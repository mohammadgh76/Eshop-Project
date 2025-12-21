using Common.Application;
using Shop.Application.Comment.ChangStatus;
using Shop.Application.Comment.Create;
using Shop.Application.Comment.Edit;
using Shop.Query.Comment.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Presentation.Facade.Comment
{
    public interface ICommentFacade
    {
        Task<OperationResult> ChangeStatus(ChangStatusCommentCommand command);
        Task<OperationResult> Edit(EditCommentCommand command);
        Task<OperationResult> Create(CreatCommentCommand command);

        Task<OperationResult> DeleteComment(long commentId);
        Task<CommentDTO> GetById(long id);
        Task<CommentFilterResult> GetByFilter(CommentFilterParam param);

    }
}
