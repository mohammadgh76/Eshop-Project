using AutoMapper;
using Common.AspNetCore;
using Google.Type;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Shop.Api.ViewModel;
using Shop.Application.User.AddAddress;
using Shop.Application.User.DeleteAddress;
using Shop.Application.User.EditAddress;
using Shop.Application.User.SetActiveAdress;
using Shop.Presentation.Facade.User;
using Shop.Query.User.Adress.DTOs;

namespace Shop.Api.Controllers
{

    //[CustomPerrmissinChecker(Domain.RoleAgg.Enums.Permission.EditProfile)]

    public class UserAdressController : ApiController
    {
        private readonly IUserAdressFacade _userAddress;
        private readonly IMapper _mapper;
        public UserAdressController(IUserAdressFacade userAddress, IMapper mapper)
        {
            _userAddress = userAddress;
            _mapper = mapper;
        }


        [HttpGet("GetLists")]
        public async Task<ApiResult<List<AdressDto>>> GetList()
        {
            var result = await _userAddress.GetAdressList(User.GetUserId());
            return QueryResult(result);
        }

        [HttpGet("{id}")]
        public async Task<ApiResult<AdressDto?>> GetById(long id)
        {
            var result = await _userAddress.GetAdressById(id);
            return QueryResult(result);
        }


        [HttpPost("AddAdress")]
        public async Task<ApiResult> AddAddress(AddAdressViewModel viewModel)
        {
            var command = new AddAddressCommand(User.GetUserId(), viewModel.Shire, viewModel.City, viewModel.PostalCode,
                viewModel.PostalAddress, viewModel.PhoneNumber, viewModel.Name,
                viewModel.Family, viewModel.NationalCode);

            var result = await _userAddress.AddAdress(command);
            return CommandResult(result);
        }

        [HttpDelete("DeleteAdress/{addressId}")]
        public async Task<ApiResult> Delete(long addressId)
        {
            var result = await _userAddress.DeleteAdress(new DeleteAdressCommand(User.GetUserId(), addressId));
            return CommandResult(result);
        }

        [HttpPut("EditAdress")]
        public async Task<ApiResult> Edit(EditAdressViewModel viewModel)
        {

            var command = new EditAddressCommand
                (
                    viewModel.Id, User.GetUserId(), viewModel.Shire,
                    viewModel.City, viewModel.PostalCode,
                    viewModel.PostalAddress, viewModel.PhoneNumber,
                    viewModel.Name,
                    viewModel.Family, viewModel.NationalCode
                );

            command.UserId = User.GetUserId();
            var result = await _userAddress.EditAdress(command);
            return CommandResult(result);
        }
        [HttpPut("SetActiveAddress/{addressId}")]
        public async Task<ApiResult> SetAddressActive(long addressId)
        {
            var command = new SetActiveAdressCommand(User.GetUserId(), addressId);

            var result = await _userAddress.SetActiveAdress(command);
            return CommandResult(result);
        }
    }
}
