using Common.Query;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructure.Persistent.EF;
using Shop.Query.Role.DTOs;

namespace Shop.Query.Role.GetById
{
    public class GetRoleByIdHandler : IBaseQueryHandler<GetRoleById, RoleDTO>
    {
        private readonly ShopContext shopContext;

        public GetRoleByIdHandler(ShopContext shopContext)
        {
            this.shopContext = shopContext;
        }

        public async Task<RoleDTO> Handle(GetRoleById request, CancellationToken cancellationToken)
        {
            var role = await shopContext.Roles.FirstOrDefaultAsync(r=> r.Id == request.RoleId);
            if (role == null)
            {
                return null;
            }

            var model = new RoleDTO()
            {
                Id = request.RoleId,
                DateTime = role.CreationDate,
                Title = role.Title,
                Permissions = role.Permissions.Select(s=> s.PermissionRole).ToList(),
            };

            return model;
        }
    }
}
