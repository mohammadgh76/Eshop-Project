using Common.Application;
using Shop.Application.User.AddAddress;
using Shop.Application.User.AddToken;
using Shop.Application.User.ChangePassword;
using Shop.Application.User.ChargeWallet;
using Shop.Application.User.Create;
using Shop.Application.User.DeleteAddress;
using Shop.Application.User.Edit;
using Shop.Application.User.EditAddress;
using Shop.Application.User.Register;
using Shop.Application.User.RemoveToken;
using Shop.Application.User.ReNewToken;
using Shop.Application.User.RevokeAllTokenFamilies;
using Shop.Application.User.RevokeTokenFamily;
using Shop.Application.User.RotateToken;
using Shop.Query.User.Adress.DTOs;
using Shop.Query.User.Adress.GetById;
using Shop.Query.User.DTOs;
using Shop.Query.User.UserSessionDtos;
using Shop.Query.User.UserTokens.DTOs;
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
        Task<OperationResult> EditAdress(EditAddressCommand command);
        Task<OperationResult> AddUserTokens(AddTokenCommand command);
        Task<OperationResult> Register(UserRegisterCommand command);
        Task<OperationResult> ReNewToken(ReNewTokenCommand command);
        Task<OperationResult> RemoveToken(RemoveTokenCommand removeToken);
        Task<OperationResult> ChangePassword(ChangePasswordCommand command);
        Task<OperationResult> RotateUserToken(RotateTokenCommand command);
        Task<OperationResult> RevokeTokenFamily(RevokeTokenFamilyCommand command);
        Task<OperationResult> RevokeAllTokenFamilies(RevokeAllTokenFamiliesCommand command);

        Task<List<UserSessionDto>> GetActiveSessions(long UserID);

        Task<UserDTO> GetById(long id);
        Task<UserDTO> GetByPhoneNumber(string phoneNumber);
        Task<UserFilterResult> GetByFilter(UserFilterParams @params);
        Task<UserTokenDto> GetUserRefreshTokenDto(string refreshToken);
        Task<UserTokenDto> GetUserTokenDto(string JwtToken);


    }
}
