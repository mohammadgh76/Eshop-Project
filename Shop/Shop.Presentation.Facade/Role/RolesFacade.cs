using Common.Application;
using MediatR;
using Shop.Application.Role.Create;
using Shop.Application.Role.Delete;
using Shop.Application.Role.Edit;
using Shop.Query.Role.DTOs;
using Shop.Query.Role.GetById;
using Shop.Query.Role.GetRoles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace Shop.Presentation.Facade.Role
{
    internal class RolesFacade : IRoleFacade
    {
        private readonly IMediator mediator;

        public RolesFacade(IMediator? mediator)
        {
            this.mediator = mediator;
        }

        public Task<OperationResult> Create(RoleCreateCommand command)
        {
            return mediator.Send(command);
        }

        public Task<OperationResult> Edit(RoleEditCommand command)
        {
            return mediator.Send(command);
        }

        public Task<RoleDTO> GetById(long id)
        {
            return mediator.Send(new GetRoleById(id));
        }

        public Task<List<RoleDTO>> GetRoles()
        {
            return mediator.Send(new GetListOfRoles());

        }

        public Task<OperationResult> RemoveRole(long Id)
        {
            return mediator.Send(new DeleteRoleCommand(Id));
        }
    }
}
