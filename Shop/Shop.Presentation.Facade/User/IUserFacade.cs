using Common.Application;
using Shop.Application.User.AddAddress;
using Shop.Application.User.ChargeWallet;
using Shop.Application.User.Create;
using Shop.Application.User.DeleteAddress;
using Shop.Application.User.Edit;
using Shop.Application.User.Register;
using Shop.Query.User.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Presentation.Facade.User
{
    public interface IUserFacade
    {
        Task<OperationResult> AddAdrress(AddAddressCommand command);
        Task<OperationResult> ChargeWallet(ChargeUserWalletCommand command);
        Task<OperationResult> Create(CreateUserCommand command);
        Task<OperationResult> DeleteAdrress(DeleteAdressCommand command);
        Task<OperationResult> Edit(EditUserCommand command);
        Task<OperationResult> Register(UserRegisterCommand command);
        Task<UserDTO> GetById(long id);
        Task<UserDTO> GetByPhoneNumber(string phoneNumber);
        Task<UserFilterResult> GetByFilter(UserFilterParams @params);

    }
}
