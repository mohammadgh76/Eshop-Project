using Common.Query;
using Shop.Query.User.Adress.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Query.User.Adress.GetById
{
    public class GetAdressById : IBaseQuery<AdressDto>
    {
        public long AdressId { get; set; }

        public GetAdressById(long adressId)
        {
            AdressId = adressId;
        }
    }
}
