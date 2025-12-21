using AutoMapper;
using Common.AspNetCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Shop.Api.ViewModel;
using Shop.Application.User.AddAddress;
using Shop.Application.User.ChangePassword;
using Shop.Application.User.ChargeWallet;
using Shop.Application.User.Create;
using Shop.Application.User.DeleteAddress;
using Shop.Application.User.Edit;
using Shop.Application.User.EditAddress;
using Shop.Presentation.Facade.User;
using Shop.Query.User.DTOs;

namespace Shop.Api.Controllers
{
    [Authorize]
    public class UserController : ApiController
    {
        private readonly IUserFacade userFacade;
        private readonly IMapper mapper;
        public UserController(IUserFacade userFacade)
        {
            this.userFacade = userFacade;
        }

        //[CustomPerrmissinChecker(Domain.RoleAgg.Enums.Permission.PanelAdmin)]
        [HttpPost("CreateUser")]
        public async Task<ApiResult> CreateUser(CreateUserCommand command)
        {
            var res = await userFacade.Create(command);
            return CommandResult(res);
        }

        [HttpPut("current")]
        public async Task<ApiResult> EditCurrentUser([FromForm] EditUserViewModel command)
        {
            var commandModel = new EditUserCommand(User.GetUserId(), command.Avatar, command.Name, command.Family,
                command.PhoneNumber, command.Email, command.Gender);

            var result = await userFacade.Edit(commandModel);
            return CommandResult(result);
        }

        [HttpPut("EditUser")]
        public async Task<ApiResult> EditUser([FromForm] EditUserCommand command)
        {
            command.UserId = User.GetUserId();
            var res = await userFacade.Edit(command);
            return CommandResult(res);
        }

        [CustomPerrmissinChecker(Domain.RoleAgg.Enums.Permission.Change_Password)]

        [HttpPut("changepassword")]
        public async Task<ApiResult> ChangePassword(ChangePasswordViewModel command)
        {
            

            var userId = User.GetUserId();
            var changePasswordModel = new ChangePasswordCommand(command.Password, command.CurrentPassword, userId);
            var res = await userFacade.ChangePassword(changePasswordModel);
            return CommandResult(res);
        }


        [HttpPost("AddAdrres")]
        public async Task<ApiResult> AddAdrres(AddAddressCommand command)
        {
            var res = await userFacade.AddAdrress(command);
            return CommandResult(res);
        }

        [HttpPost("ChargWallet")]
        public async Task<ApiResult> ChargWallet(ChargeUserWalletCommand command)
        {
            var res = await userFacade.ChargeWallet(command);
            return CommandResult(res);
        }

        [HttpPut("EditAdrres")]
        public async Task<ApiResult> EditAdrres(EditAddressCommand command)
        {
            var res = await userFacade.EditAdress(command);
            return CommandResult(res);
        }

        [HttpDelete("DeleteAdrres")]
        public async Task<ApiResult> DeleteAdrres(DeleteAdressCommand command)
        {
            var res = await userFacade.DeleteAdrress(command);
            return CommandResult(res);
        }

        [HttpGet("GetUserById{id}")]
        public async Task<ApiResult<UserDTO>> GetUserById(long id)
        {
            var res = await userFacade.GetById(id);
            return QueryResult(res);
        }

        [HttpGet("GetUserByPhone{PhoneNumber}")]
        public async Task<ApiResult<UserDTO>> GetUserByPhone(string PhoneNumber)
        {
            var res = await userFacade.GetByPhoneNumber(PhoneNumber);
            return QueryResult(res);
        }

        [HttpGet("GetUserByFilter")]
        public async Task<ApiResult<UserFilterResult>> GetUserByFilter([FromQuery]UserFilterParams @params)
        {
            var res = await userFacade.GetByFilter(@params);
            return QueryResult(res);
        }

        [HttpGet("CurrentUser")]
        public async Task<ApiResult<UserDTO>> GetCurrentUser()
        {
            var result = await userFacade.GetById(User.GetUserId());
            return QueryResult(result);
        }
    }
}
