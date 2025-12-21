using Common.Application;
using Shop.Application.Role.Create;
using Shop.Application.Role.Delete;
using Shop.Application.Role.Edit;
using Shop.Query.Role.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Presentation.Facade.Role
{
    public interface IRoleFacade
    {
        Task<OperationResult> Create(RoleCreateCommand command);
        Task<OperationResult> Edit(RoleEditCommand command);
        Task<OperationResult> RemoveRole(long Id);

        Task<RoleDTO> GetById(long id);
        Task<List<RoleDTO>> GetRoles();


    }
}
