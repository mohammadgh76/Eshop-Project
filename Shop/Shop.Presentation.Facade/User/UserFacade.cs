using Common.Application;
using MediatR;
using Shop.Application.User.AddAddress;
using Shop.Application.User.ChargeWallet;
using Shop.Application.User.Create;
using Shop.Application.User.DeleteAddress;
using Shop.Application.User.Edit;
using Shop.Application.User.Register;
using Shop.Query.User.DTOs;
using Shop.Query.User.GetbyFilter;
using Shop.Query.User.GetById;
using Shop.Query.User.GetByPhonnember;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace Shop.Presentation.Facade.User
{
    internal class UserFacade : IUserFacade
    { 
        private readonly IMediator mediator;

        public UserFacade(IMediator mediator)
        {
            this.mediator = mediator;
        }

        public Task<OperationResult> AddAdrress(AddAddressCommand command)
        {
            return mediator.Send(command);  
        }

        public Task<OperationResult> ChargeWallet(ChargeUserWalletCommand command)
        {
            return mediator.Send(command);
        }

        public Task<OperationResult> Create(CreateUserCommand command)
        {
            return mediator.Send(command);
        }

        public Task<OperationResult> DeleteAdrress(DeleteAdressCommand command)
        {
            return mediator.Send(command);
        }

        public Task<OperationResult> Edit(EditUserCommand command)
        {
            return mediator.Send(command);
        }

        public Task<OperationResult> Register(UserRegisterCommand command)
        {
            return mediator.Send(command);
        }
        public Task<UserFilterResult> GetByFilter(UserFilterParams @params)
        {
            return mediator.Send(new GetUserByFilter(@params));

        }

        public Task<UserDTO> GetById(long id)
        {
            return mediator.Send(new GetUserByIdQuery(id));

        }

        public Task<UserDTO> GetByPhoneNumber(string phoneNumber)
        {
            return mediator.Send(new GetUserByPhoneNumberQuery(phoneNumber));

        }


    }
}
