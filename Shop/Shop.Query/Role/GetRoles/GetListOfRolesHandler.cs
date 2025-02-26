using Common.Query;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructure.Persistent.EF;
using Shop.Query.Role.DTOs;

namespace Shop.Query.Role.GetRoles
{
    public class GetListOfRolesHandler : IBaseQueryHandler<GetListOfRoles, List<RoleDTO>>
    {
        private readonly ShopContext shopContext;

        public GetListOfRolesHandler(ShopContext shopContext)
        {
            this.shopContext = shopContext;
        }
        public async Task<List<RoleDTO>> Handle(GetListOfRoles request, CancellationToken cancellationToken)
        {
            //var role = await shopContext.Roles.OrderByDescending(r=> r.Id).ToListAsync();
            //if (role == null)
            //{
            //    return null;
            //}

            //var model = new List<RoleDTO>();
            //role.ForEach(s => model.Add( new RoleDTO()
            //{
            //    Id = s.Id,
            //    DateTime = s.CreationDate,
            //    Title = s.Title,
            //    Permissions = s.Permissions.Select(s => s.PermissionRole).ToList(),
            //}));

            //return model;

            return await shopContext.Roles.Select(role => new RoleDTO()
            {
                Id = role.Id,
                DateTime = role.CreationDate,
                Permissions = role.Permissions.Select(s => s.PermissionRole).ToList(),
                Title = role.Title
            }).ToListAsync(cancellationToken);

        }
    }
}
