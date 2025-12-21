using Common.Domain;
using Shop.Domain.RoleAgg.Enums;

namespace Shop.Domain.RoleAgg
{
    public class RolePermission : BaseEntity
    {

        private RolePermission()
        {
            
        }
        public RolePermission(Permission rolePermission)
        {
            PermissionRole = rolePermission;
        }

        public long RoleId { get; set; }
        public Permission PermissionRole { get; set; }
    }
}
