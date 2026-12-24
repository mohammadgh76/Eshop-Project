using Common.Application;
using Common.Application.SecurityUtil;
using MediatR;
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
using Shop.Query.User.DTOs;
using Shop.Query.User.GetbyFilter;
using Shop.Query.User.GetById;
using Shop.Query.User.GetByPhonnember;
using Shop.Query.User.GetUserActiveSession;
using Shop.Query.User.UserSessionDtos;
using Shop.Query.User.UserTokens.DTOs;
using Shop.Query.User.UserTokens.GetByJwtToken;
using Shop.Query.User.UserTokens.GetByRefreahToken;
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

        public Task<OperationResult> EditAdress(EditAddressCommand command)
        {
            return mediator.Send(command);
        }

        public Task<OperationResult> AddUserTokens(AddTokenCommand command)
        {
            return mediator.Send(command);
        }

        public Task<UserTokenDto> GetUserRefreshTokenDto(string refreshToken)
        {
            var HashRefreshToken = Sha256Hasher.Hash(refreshToken);
            return mediator.Send(new GetUserTokenByRefreshTokenQuery(HashRefreshToken));
        }

        public Task<OperationResult> ReNewToken(ReNewTokenCommand command)
        {
            return mediator.Send(command);
        }

        public Task<UserTokenDto> GetUserTokenDto(string JwtToken)
        {
            var HashJwtToken = Sha256Hasher.Hash(JwtToken);
            return mediator.Send(new GetUserTokenByJwtQuery(HashJwtToken));
        }

        public async Task<OperationResult> RemoveToken(RemoveTokenCommand removeToken)
        {
            var result = await mediator.Send(removeToken);

            if (result.Status != OperationResultStatus.Success)
                return OperationResult.Error();

            return OperationResult.Success();
        }

        public async Task<OperationResult> ChangePassword(ChangePasswordCommand command)
        {
            return await mediator.Send(command);
        }

        public async Task<OperationResult> RotateUserToken(RotateTokenCommand command)
        {
            return await mediator.Send(command);
        }

        public async Task<OperationResult> RevokeTokenFamily(RevokeTokenFamilyCommand command)
        {
            return await mediator.Send(command);
        }

        public async Task<List<UserSessionDto>> GetActiveSessions(long UserID)
        {
            return await mediator.Send(new GetUserActiveSessionQuery(UserID));
        }

        public async Task<OperationResult> RevokeAllTokenFamilies(RevokeAllTokenFamiliesCommand command)
        {
            return await mediator.Send(command);
        }
    }
}
