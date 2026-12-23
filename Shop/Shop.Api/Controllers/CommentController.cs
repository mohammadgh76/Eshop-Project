using Common.AspNetCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Shop.Application.Comment.ChangStatus;
using Shop.Application.Comment.Create;
using Shop.Application.Comment.Edit;
using Shop.Domain.CommentAgg;
using Shop.Presentation.Facade.Comment;
using Shop.Query.Comment.DTOs;

namespace Shop.Api.Controllers
{
    public class CommentController : ApiController
    {
        private readonly ICommentFacade commentFacade;

        public CommentController(ICommentFacade commentFacade)
        {
            this.commentFacade = commentFacade;
        }

        [HttpGet("GetComment{id}")]
        public async Task<ActionResult<ApiResult<CommentDTO>>> GetComment(long id)
        {
            var res = await commentFacade.GetById(id);
            return QueryResultAction(res);
        }


        //[Authorize]
        [HttpPost("CreateComment")]
        public async Task<ApiResult> CreateComment(CreatCommentCommand command)
        {
            var res = await commentFacade.Create(command);
            return CommandResult(res);
        }
        //[Authorize]
        [CustomPerrmissinChecker(Domain.RoleAgg.Enums.Permission.Comment_Managment_User)]
        [HttpPost("CreateCommentAction")]
        public async Task<ActionResult<ApiResult>> CreateCommentAction(CreatCommentCommand command)
        {
            var res = await commentFacade.Create(command);
            return CommandResultAction(res);
        }

        //[CustomPerrmissinChecker(Domain.RoleAgg.Enums.Permission.Comment_Managment_User)]

        [HttpPut("EditCommentCommand")]
        public async Task<ApiResult> EditComment(EditCommentCommand command)
        {
            var res = await commentFacade.Edit(command);
            return CommandResult(res);
        }

        //[CustomPerrmissinChecker(Domain.RoleAgg.Enums.Permission.Comment_Managment_Admin)]

        [HttpPut("ChangeStatus")]
        public async Task<ApiResult> ChangeStatus(ChangStatusCommentCommand command)
        {
            var res = await commentFacade.ChangeStatus(command);
            return CommandResult(res);
        }

        [HttpGet("GetByFilter")]
        public async Task<ApiResult<CommentFilterResult>> GetByFilter([FromQuery] CommentFilterParam param)
        {
            var res = await commentFacade.GetByFilter(param);
            return QueryResult(res);
        }

        [HttpGet("productComments")]
        public async Task<ApiResult<CommentFilterResult>> GetProductComments(long productId , int pageId = 1, int take = 10)
        {
            var result = await commentFacade.GetByFilter(new CommentFilterParam()
            {
                UserId= User.GetUserId(),
                ProductId = productId,
                PageId = pageId,
                Take = take,
                CommentStaus = CommentStaus.Accepted
            });
            return QueryResult(result);
        }
        [HttpDelete("DeleteComment{commentId}")]
        public async Task<ApiResult> DeleteComment(long commentId)
        {
            var res = await commentFacade.DeleteComment(commentId);
            return CommandResult(res);
        }
    }
}
