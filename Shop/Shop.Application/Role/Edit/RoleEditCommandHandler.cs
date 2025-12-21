using Common.Application;
using Shop.Domain.RoleAgg;
using Shop.Domain.RoleAgg.IRoleRepo;

namespace Shop.Application.Role.Edit
{
    internal class RoleEditCommandHandler : IBaseCommandHandler<RoleEditCommand>
    {
        private readonly IRoleRepo roleRepo;

        public RoleEditCommandHandler(IRoleRepo roleRepo)
        {
            this.roleRepo = roleRepo;
        }
        public async Task<OperationResult> Handle(RoleEditCommand request, CancellationToken cancellationToken)
        {
            var role = await roleRepo.GetTracking(request.Id);
            if (role == null)
            {
                return OperationResult.NotFound();
            }

            role.Edit(request.Title);
            var rolepermissions = new List<RolePermission>();

            request.Permissions.ForEach(permission => rolepermissions.Add(new RolePermission(permission)));
            role.SetPermissions(rolepermissions);

            await roleRepo.Save();
            return OperationResult.Success();
        }
    }
}
