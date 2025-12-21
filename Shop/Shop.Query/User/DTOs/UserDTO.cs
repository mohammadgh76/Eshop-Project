using Common.Query;
using Shop.Domain.UserAgg.Enums;
using Shop.Domain.UserAgg;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Common.Query.Filters;

namespace Shop.Query.User.DTOs
{
    public class UserDTO : BaseDTO
    {
        public string Name { get; set; }
        public string Family { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string AvatarName { get; set; }
        public bool IsActive { get; set; }
        public Gender Gender { get; set; }
        public List<UserRoleDTO> Roles { get; set; }
    }

    public class UserRoleDTO
    {
        public string Tilte { get; set; }
        public long RoleId { get; set; }
    }

    public class UserFilterData : BaseDTO
    {
        public string Name { get; set; }
        public string Family { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string AvatarName { get; set; }
        public Gender Gender { get; set; }
    }

    public class UserFilterResult : BaseFilter<UserFilterData, UserFilterParams>
    {

    }

    public class UserFilterParams : BaseFilterParam
    {
        public long Id { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }

    }

}
