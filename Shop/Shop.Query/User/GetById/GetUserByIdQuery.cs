using Common.Query;
using Shop.Query.User.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Query.User.GetById
{
    public class GetUserByIdQuery : IBaseQuery<UserDTO>
    {
        public long UserId { get; set; }

        public GetUserByIdQuery(long userId)
        {
            UserId = userId;
        }
    }
}
