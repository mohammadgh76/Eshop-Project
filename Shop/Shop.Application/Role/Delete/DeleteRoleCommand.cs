using Common.Application;
using Shop.Domain.RoleAgg.IRoleRepo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Application.Role.Delete
{
    public class DeleteRoleCommand : IBaseCommand
    {
        public DeleteRoleCommand(long id)
        {
            Id = id;
        }

        public long Id { get; set; }
    }

    public class DeleteRoleCommandHandler : IBaseCommandHandler<DeleteRoleCommand>
    {
        private readonly IRoleRepo roleRepo;

        public DeleteRoleCommandHandler(IRoleRepo roleRepo)
        {
            this.roleRepo = roleRepo;
        }

        public async Task<OperationResult> Handle(DeleteRoleCommand request, CancellationToken cancellationToken)
        {
            var role = await roleRepo.GetAsync(request.Id);
            if (role == null)
            {
                return OperationResult.NotFound();
            }

            await roleRepo.DeleteRole(role);
            await roleRepo.Save();

            return OperationResult.Success();
        }
    }

}
