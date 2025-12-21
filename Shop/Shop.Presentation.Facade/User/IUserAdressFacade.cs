using Common.Application;
using Shop.Application.User.AddAddress;
using Shop.Application.User.DeleteAddress;
using Shop.Application.User.EditAddress;
using Shop.Application.User.SetActiveAdress;
using Shop.Query.User.Adress.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Presentation.Facade.User
{
    public interface IUserAdressFacade
    {
        Task<AdressDto> GetAdressById(long AdressId);
        Task<List<AdressDto>> GetAdressList(long UserId);

        Task<OperationResult> AddAdress(AddAddressCommand command);
        Task<OperationResult> EditAdress(EditAddressCommand command);
        Task<OperationResult> DeleteAdress(DeleteAdressCommand command);
        Task<OperationResult> SetActiveAdress(SetActiveAdressCommand command);

    }
}
