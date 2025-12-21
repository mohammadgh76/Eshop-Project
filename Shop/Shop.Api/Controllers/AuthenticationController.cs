using Common.Application;
using Common.Application.SecurityUtil;
using Common.AspNetCore;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Shop.Api.Infra.JwtUtilt;
using Shop.Api.ViewModel.Auth;
using Shop.Application.User.AddToken;
using Shop.Application.User.Register;
using Shop.Domain.UserAgg;
using Shop.Presentation.Facade.User;
using Shop.Query.User.DTOs;
using System.Net.WebSockets;
using System.Runtime.Intrinsics.Arm;
using UAParser;

namespace Shop.Api.Controllers
{

    public class AuthenticationController : ApiController
    {
        private readonly IUserFacade userFacade;
        IConfiguration configuration;

        public AuthenticationController(IUserFacade userFacade, IConfiguration configuration)
        {
            this.userFacade = userFacade;
            this.configuration = configuration;
        }

        [HttpPost("Login")]
        public async Task<ApiResult<LoginDto>> LoginUser(LoginViewModel loginViewModel)
        {
            var user = await userFacade.GetByPhoneNumber(loginViewModel.PhoneNumber);
            if (user == null) 
            {
                var res = OperationResult<LoginDto>.Error("کاربر با مشخصات وارد شده یافت نشد");
                return CommandResult(res);
            }

            if (Sha256Hasher.IsCompare(user.Password, loginViewModel.Password) is false)
            {
                var res = OperationResult<LoginDto>.Error("پسورد اشتباه است");
                return CommandResult(res);
            }

            if (user.IsActive == false)
            {
                var res = OperationResult<LoginDto>.Error("کاربر فعال نیست");
                return CommandResult(res);
            }

            var uaParser = Parser.GetDefault();
            var header = HttpContext.Request.Headers["user-agent"].ToString();
            var device = "windows";
            if (header != null)
            {
                var info = uaParser.Parse(header);
                device = $"{info.Device.Family}/{info.OS.Family} {info.OS.Major}.{info.OS.Minor} - {info.UA.Family}";
            }

            var token = JwtTokenBuilder.BuildToken(user, configuration);
            var refreshToken = Guid.NewGuid().ToString();

            var hashJwt = Sha256Hasher.Hash(token);
            var hashRefreshToken = Sha256Hasher.Hash(refreshToken);

            var tokenResult = await userFacade.AddUserTokens(new AddTokenCommand(hashJwt, hashRefreshToken, DateTime.Now.AddDays(7), DateTime.Now.AddDays(8),device,user.Id));
            if (tokenResult.Status != OperationResultStatus.Success)
            {
                var res2 = OperationResult<LoginDto>.Error();
                return CommandResult(res2);
            }

            return new ApiResult<LoginDto>()
            {
                Data = new LoginDto()
                {
                    Token = token,
                    RefreshToken = refreshToken,
                },
                IsSuccess = true,
                MetaData = null
            };
        }

        [HttpPost("Register")]
        public async Task<ApiResult> Register(RegisterViewModel registerViewModel)
        {
            var command = new UserRegisterCommand(registerViewModel.PhoneNumber, registerViewModel.Password,registerViewModel.Email);
            var res = await userFacade.Register(command);
            //Console.WriteLine(CommandResult(res));
            return CommandResult(res);
        }

        [HttpPost("RefreshTokens")]
        public async Task<ApiResult<LoginDto>> RefreshToken([FromQuery] string RefreshToken)
        {
            var res = await userFacade.GetUserRefreshTokenDto(RefreshToken);
            if (res == null)
            {
                return CommandResult(OperationResult<LoginDto>.NotFound());
            }

            if (res.JwtTokenExpireDate > DateTime.Now)
            {
                return CommandResult(OperationResult<LoginDto>.Error("توکن هنوز منقضی نشده است"));

            }

            if (res.RefreshTokenExpireDate > DateTime.Now)
            {
                return CommandResult(OperationResult<LoginDto>.Error(" رفرش توکن هنوز منقضی نشده است"));

            }

            await userFacade.ReNewToken(new Application.User.ReNewToken.ReNewTokenCommand(res.Id, res.UserID));

            var user = await userFacade.GetById(res.UserID);

            var parser = Parser.GetDefault();
            var userInfo = parser.Parse(HttpContext.Request.Headers.UserAgent);
            var device = $"{userInfo.Device.Family}-{userInfo.Device.Model}-{userInfo.Device.Brand}-" +
                $" {userInfo.OS.Family} - {userInfo.OS.Major} - {userInfo.OS.Minor} -" +
                $"{userInfo.UA.Family}";

            var token = JwtTokenBuilder.BuildToken(user, configuration);
            var refreshToken = Guid.NewGuid().ToString();


            var hashToken = Sha256Hasher.Hash(token);
            var hashRefreshToken = Sha256Hasher.Hash(refreshToken);

            await userFacade.AddUserTokens(new Application.User.AddToken.AddTokenCommand(hashToken, hashRefreshToken, DateTime.Now.AddDays(7),
                 DateTime.Now.AddDays(8), device, user.Id));

            return new ApiResult<LoginDto>()
            {
                Data = new LoginDto()
                {
                    Token = token,
                    RefreshToken = refreshToken,
                },
                IsSuccess = true,
                MetaData = null
            };

        }

        //[Authorize]
        //[HttpDelete("LogOut")]
        //public async Task<ApiResult> LogOut()
        //{
        //    //var token = HttpContext.Request.Headers.Authorization.ToString().Replace("bearer", "");

        //    var token = await HttpContext.GetTokenAsync("access_token");
        //    var res = await userFacade.GetUserTokenDto(token);
        //    if (res is null)
        //    {
        //        return CommandResult(OperationResult.NotFound());
        //    }

        //    var user = await userFacade.GetById(res.UserID);

        //    await userFacade.ReNewToken(new Application.User.ReNewToken.ReNewTokenCommand(res.UserID, res.Id));
        //    return CommandResult(OperationResult.Success());
        //}

        [Authorize]
        [HttpDelete("logout")]
        public async Task<ApiResult> Logout()
        {
            var token = await HttpContext.GetTokenAsync("access_token");
            var result = await userFacade.GetUserTokenDto(token);
            if (result == null)
                return CommandResult(OperationResult.NotFound());

            await userFacade.RemoveToken(new Application.User.RemoveToken.RemoveTokenCommand(result.UserID, result.Id));
            return CommandResult(OperationResult.Success());
        }

    }
}
