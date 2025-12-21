using Common.Application;
using Shop.Domain.RoleAgg;
using Shop.Domain.RoleAgg.IRoleRepo;

namespace Shop.Application.Role.Create
{
    internal class RoleCreateCommandHandler : IBaseCommandHandler<RoleCreateCommand>
    {
        private readonly IRoleRepo roleRepo;

        public RoleCreateCommandHandler(IRoleRepo roleRepo)
        {
            this.roleRepo = roleRepo;
        }

        public async Task<OperationResult> Handle(RoleCreateCommand request, CancellationToken cancellationToken)
        {
            var permissions = new List<RolePermission>();
            request.Permissions.ForEach(f =>
            {
                permissions.Add(new RolePermission(f));
            });
            var role = new Domain.RoleAgg.Role(request.Title, permissions);
            await roleRepo.Add(role);
            await roleRepo.Save();

            return OperationResult.Success();

        }
    }
}
