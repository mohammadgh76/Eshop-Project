using Common.Application;
using MediatR;
using Shop.Application.User.AddAddress;
using Shop.Application.User.DeleteAddress;
using Shop.Application.User.EditAddress;
using Shop.Application.User.SetActiveAdress;
using Shop.Query.User.Adress.DTOs;
using Shop.Query.User.Adress.GetAdressLists;
using Shop.Query.User.Adress.GetById;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Presentation.Facade.User
{
    internal class UserAdressFacade : IUserAdressFacade
    {
        private readonly IMediator mediator;

        public UserAdressFacade(IMediator mediator)
        {
            this.mediator = mediator;
        }

        public async Task<OperationResult> AddAdress(AddAddressCommand command)
        {
            return await mediator.Send(command);
        }

        public async Task<OperationResult> DeleteAdress(DeleteAdressCommand command)
        {
            return await mediator.Send(command);
        }

        public async Task<OperationResult> EditAdress(EditAddressCommand command)
        {
            return await mediator.Send(command);
        }

        public async Task<AdressDto> GetAdressById(long AdressId)
        {
            return await mediator.Send(new GetAdressById(AdressId));
        }

        public async Task<List<AdressDto>> GetAdressList(long UserId)
        {
            return await mediator.Send(new GetAdressesList(UserId));

        }

        public async Task<OperationResult> SetActiveAdress(SetActiveAdressCommand command)
        {
            return await mediator.Send(command);
        }
    }
}
