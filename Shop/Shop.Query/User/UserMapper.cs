using Shop.Infrastructure.Persistent.EF;
using Shop.Query.User.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Query.User
{
    public static class UserMapper
    {
        public static UserDTO MapUserToUserDTO(this Domain.UserAgg.User user)
        {
            return new UserDTO
            {
                Id = user.Id,
                Name = user.Name,
                AvatarName = user.AvatarName,
                DateTime = user.CreationDate,
                Email = user.Email,
                Family = user.Family,
                Gender = user.Gender,
                Password = user.Password,
                PhoneNumber = user.PhoneNumber, IsActive = user.IsActive,
                Roles = user.Roles.Select(s => new UserRoleDTO()
                {
                     RoleId = s.RoleId,
                     Tilte = ""
                }).ToList(),
            };
        }

        public static  UserFilterData MapUserToUserFilterData(this Domain.UserAgg.User user)
        {
            return new UserFilterData
            {
                Id = user.Id,
                Name = user.Name,
                AvatarName = user.AvatarName,
                DateTime = user.CreationDate,
                Email = user.Email,
                Family = user.Family,
                Gender = user.Gender,
                PhoneNumber = user.PhoneNumber,
            };
        }

        public static void SetRolesTilte(this UserDTO userDTO, ShopContext shopContext)
        {
            var roleIds = userDTO.Roles.Select(s => s.RoleId);
            var res = shopContext.Roles.Where(s => roleIds.Contains(s.Id)).ToList();
            
            var roles = new List<UserRoleDTO>();

            roles = res.Select(s => new UserRoleDTO() { RoleId = s.Id, Tilte = s.Title }).ToList();  

            userDTO.Roles = roles;
        }
    }
}
