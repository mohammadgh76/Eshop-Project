using Common.Query;
using Shop.Query.User.Adress.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Query.User.Adress.GetAdressLists
{
    public class GetAdressesList : IBaseQuery<List<AdressDto>>
    {
        public long UserId { get; set; }

        public GetAdressesList(long userId)
        {
            UserId = userId;
        }
    }
}
