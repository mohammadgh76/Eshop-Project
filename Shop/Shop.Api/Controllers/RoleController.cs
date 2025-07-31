using Common.AspNetCore;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Shop.Application.Role.Create;
using Shop.Application.Role.Edit;
using Shop.Presentation.Facade.Role;
using Shop.Query.Role.DTOs;

namespace Shop.Api.Controllers
{

    [CustomPerrmissinChecker(Domain.RoleAgg.Enums.Permission.PanelAdmin)]
    public class RoleController : ApiController
    {
        private readonly IRoleFacade roleFacade;

        public RoleController(IRoleFacade roleFacade)
        {
            this.roleFacade = roleFacade;
        }

        [HttpPost("CreateRole")]
        public async Task<ApiResult> CreateRole(RoleCreateCommand command)
        {
            var res = await roleFacade.Create(command);
            return CommandResult(res);
        }

        [HttpPut("EditRole")]
        public async Task<ApiResult> EditRole(RoleEditCommand command)
        {
            var res = await roleFacade.Edit(command);
            return CommandResult(res);
        }

        [HttpGet("{id}")]
        public async Task<ApiResult<RoleDTO>> GetRole(long id)
        {
            var res = await roleFacade.GetById(id);
            return QueryResult(res);
        }

        [HttpGet("GetRolesLists")]
        public async Task<ApiResult<List<RoleDTO>>> GetRolesLists()
        {
            var res = await roleFacade.GetRoles();
            return QueryResult(res);
        }
    }
}
