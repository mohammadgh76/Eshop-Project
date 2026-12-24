using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Query.User.UserSessionDtos
{
    public class UserSessionDto
    {
        public string Device { get; set; }
        public long UserID { get; set; }
        public Guid TokenFamilyId { get; private set; }
       public DateTime CreatedAt {get; set;}
        public DateTime LastActivityAt { get; set; }
        public DateTime RefreshTokenExpireDate { get; set; }

        public bool IsCurrent { get; set; }

    }
}
