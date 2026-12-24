using Common.Application;
using Common.Application.SecurityUtil;
using Common.AspNetCore;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Shop.Api.Infra.JwtUtilt;
using Shop.Api.ViewModel.Auth;
using Shop.Application.User.AddToken;
using Shop.Application.User.Register;
using Shop.Application.User.RevokeAllTokenFamilies;
using Shop.Application.User.RevokeTokenFamily;
using Shop.Application.User.RotateToken;
using Shop.Presentation.Facade.User;
using Shop.Query.User.UserSessionDtos;
using System.Security.Cryptography;
using UAParser;

namespace Shop.Api.Controllers
{
    public class AuthenticationController : ApiController
    {
        private const string RefreshCookieName = "__Host-kk-refresh";
        private const string CsrfHeaderName = "X-CSRF-TOKEN";
        private static readonly TimeSpan RefreshTokenLifetime = TimeSpan.FromDays(8);

        private readonly IUserFacade userFacade;
        private readonly IConfiguration configuration;
        private readonly IAntiforgery antiforgery;

        public AuthenticationController(
            IUserFacade userFacade,
            IConfiguration configuration,
            IAntiforgery antiforgery)
        {
            this.userFacade = userFacade;
            this.configuration = configuration;
            this.antiforgery = antiforgery;
        }

        [HttpPost("Login")]
        public async Task<ApiResult<LoginDto>> LoginUser([FromBody] LoginViewModel loginViewModel)
        {
            var user = await userFacade.GetByPhoneNumber(loginViewModel.PhoneNumber);
            if (user == null || !Sha256Hasher.IsCompare(user.Password, loginViewModel.Password))
            {
                return CommandResult(OperationResult<LoginDto>.Error("کاربر با مشخصات وارد شده یافت نشد"));
            }

            if (!user.IsActive)
            {
                return CommandResult(OperationResult<LoginDto>.Error("کاربر فعال نیست"));
            }

            var device = GetDeviceDescription();
            var accessToken = JwtTokenBuilder.BuildToken(user, configuration);
            var refreshToken = CreateRefreshToken();

            var tokenResult = await userFacade.AddUserTokens(new AddTokenCommand(
                Sha256Hasher.Hash(accessToken),
                Sha256Hasher.Hash(refreshToken),
                DateTime.UtcNow.AddDays(8), // Refresh token expiry
                DateTime.UtcNow.AddDays(7), // Access token expiry
                device,
                user.Id));

            if (tokenResult.Status != OperationResultStatus.Success)
            {
                return CommandResult(OperationResult<LoginDto>.Error(tokenResult.Message));
            }

            SetRefreshCookie(refreshToken);
            IssueCsrfRequestToken();
            Response.Headers.CacheControl = "no-store";

            return new ApiResult<LoginDto>
            {
                Data = new LoginDto { Token = accessToken },
                IsSuccess = true,
                MetaData = null
            };
        }

        [HttpPost("Register")]
        public async Task<ApiResult> Register([FromBody] RegisterViewModel registerViewModel)
        {
            var command = new UserRegisterCommand(
                registerViewModel.PhoneNumber,
                registerViewModel.Password,
                registerViewModel.Email);

            var result = await userFacade.Register(command);
            return CommandResult(result);
        }

        [HttpPost("RefreshTokens")]
        public async Task<ActionResult<ApiResult<LoginDto>>> RefreshToken()
        {
            if (!await antiforgery.IsRequestValidAsync(HttpContext))
            {
                return Unauthorized(CommandResult(OperationResult<LoginDto>.Error("درخواست نامعتبر است")));
            }

            if (!Request.Cookies.TryGetValue(RefreshCookieName, out var refreshToken) ||
                string.IsNullOrWhiteSpace(refreshToken))
            {
                ClearRefreshCookie();
                return Unauthorized(CommandResult(OperationResult<LoginDto>.NotFound()));
            }

            var stored = await userFacade.GetUserRefreshTokenDto(refreshToken);
            if (stored is null || stored.IsRevoked)
            {
                ClearRefreshCookie();
                Response.Headers.CacheControl = "no-store";
                return Unauthorized(CommandResult(OperationResult<LoginDto>.Error("نشست معتبر نیست یا باطل شده است.")));
            }

            if (stored.IsConsumed)
            {
                await userFacade.RevokeTokenFamily(
                    new RevokeTokenFamilyCommand(stored.UserID, stored.TokenFamilyId));
                ClearRefreshCookie();
                Response.Headers.CacheControl = "no-store";
                return Unauthorized(CommandResult(OperationResult<LoginDto>.Error("استفاده مجدد از Refresh Token شناسایی شد؛ نشست باطل شد.")));
            }

            var now = DateTime.UtcNow;
            if (stored.RefreshTokenExpireDate <= now || stored.JwtTokenExpireDate > now)
            {
                ClearRefreshCookie();
                Response.Headers.CacheControl = "no-store";
                return Unauthorized(CommandResult(OperationResult<LoginDto>.Error("Refresh Token منقضی است یا هنوز زمان تمدید آن نرسیده است.")));
            }

            var user = await userFacade.GetById(stored.UserID);
            if (user is null || !user.IsActive)
            {
                ClearRefreshCookie();
                Response.Headers.CacheControl = "no-store";
                return Unauthorized(CommandResult(OperationResult<LoginDto>.Error("کاربر یافت نشد یا غیرفعال است.")));
            }

            var accessToken = JwtTokenBuilder.BuildToken(user, configuration);
            var nextRefreshToken = CreateRefreshToken();

            var result = await userFacade.RotateUserToken(new RotateTokenCommand(
                    user.Id,
                    stored.Id,
                    Sha256Hasher.Hash(accessToken),
                    Sha256Hasher.Hash(nextRefreshToken),
                    DateTime.UtcNow.AddDays(7),
                    DateTime.UtcNow.AddDays(8),
                    GetDeviceDescription()));

            if (result.Status != OperationResultStatus.Success)
            {
                ClearRefreshCookie();
                Response.Headers.CacheControl = "no-store";
                return Unauthorized(CommandResult(OperationResult<LoginDto>.Error(result.Message)));
            }

            SetRefreshCookie(nextRefreshToken);
            IssueCsrfRequestToken();
            Response.Headers.CacheControl = "no-store";
            return Ok(new ApiResult<LoginDto>
            {
                Data = new LoginDto { Token = accessToken },
                IsSuccess = true,
                MetaData = null
            });
        }

        [Authorize]
        [HttpDelete("logout")]
        public async Task<ActionResult<ApiResult>> Logout()
        {
            if (!await antiforgery.IsRequestValidAsync(HttpContext))
            {
                return Unauthorized(CommandResult(OperationResult.Error("درخواست نامعتبر است")));
            }

            var accessToken = await HttpContext.GetTokenAsync("access_token");
            if (string.IsNullOrWhiteSpace(accessToken))
            {
                ClearRefreshCookie();
                return Unauthorized(CommandResult(OperationResult.NotFound()));
            }

            var storedToken = await userFacade.GetUserTokenDto(accessToken);
            if (storedToken == null)
            {
                ClearRefreshCookie();
                return Unauthorized(CommandResult(OperationResult.NotFound()));
            }

            var revokeResult = await userFacade.RevokeTokenFamily(
                new RevokeTokenFamilyCommand(storedToken.UserID, storedToken.TokenFamilyId));

            ClearRefreshCookie();
            Response.Cookies.Delete("__Host-kk-antiforgery", CreateSecureCookieOptions());
            Response.Headers.CacheControl = "no-store";

            return revokeResult.Status == OperationResultStatus.Success
                ? CommandResult(OperationResult.Success())
                : Unauthorized(CommandResult(OperationResult.Error("خروج از حساب کامل نشد")));
        }

        [Authorize]
        [HttpGet("sessions")]
        public async Task<ActionResult<ApiResult<List<UserSessionDto>>>> GetActiveSessions()
        {

            Response.Headers.CacheControl = "no-store";

            var accessToken = await HttpContext.GetTokenAsync("access_token");
            if (string.IsNullOrWhiteSpace(accessToken))
                return Unauthorized(QueryResult(OperationResult<List<UserSessionDto>>.NotFound())); 

            var currentToken = await userFacade.GetUserTokenDto(accessToken);
            if (currentToken is null || currentToken.UserID != User.GetUserId())
                return Unauthorized(CommandResult(OperationResult<List<UserSessionDto>>.NotFound()));

            var sessios = await userFacade.GetActiveSessions(User.GetUserId());
            foreach (var session in sessios)
                session.IsCurrent = session.TokenFamilyId == currentToken.TokenFamilyId;

            return QueryResult(sessios);
            
        }


        [Authorize]
        [HttpDelete("sessions/{tokenFamilyId:guid}")]
        public async Task<ActionResult<ApiResult>> RevokeSession(Guid tokenFamilyId)
        {
            Response.Headers.CacheControl = "no-store";
            if (!await antiforgery.IsRequestValidAsync(HttpContext))
                return Unauthorized(CommandResult(OperationResult.Error("درخواست نامعتبر است")));

            var result = await userFacade.RevokeTokenFamily(
                new RevokeTokenFamilyCommand(User.GetUserId(), tokenFamilyId));

            var accessToken = await HttpContext.GetTokenAsync("access_token");
            var currentToken = string.IsNullOrWhiteSpace(accessToken)
                ? null
                : await userFacade.GetUserTokenDto(accessToken);

            if (currentToken?.TokenFamilyId == tokenFamilyId)
            {
                ClearRefreshCookie();
                Response.Cookies.Delete("__Host-kk-antiforgery", CreateSecureCookieOptions());
            }

            Response.Headers.CacheControl = "no-store";
            return result.Status == OperationResultStatus.Success
                ? Ok(CommandResult(result))
                : NotFound(CommandResult(result));
        }

        [Authorize]
        [HttpDelete("sessions")]
        public async Task<ActionResult<ApiResult>> LogoutAllSessions()
        {
            Response.Headers.CacheControl = "no-store";
            if (!await antiforgery.IsRequestValidAsync(HttpContext))
                return Unauthorized(CommandResult(OperationResult.Error("درخواست نامعتبر است")));

            var result = await userFacade.RevokeAllTokenFamilies(
                new RevokeAllTokenFamiliesCommand(User.GetUserId()));

            ClearRefreshCookie();
            Response.Cookies.Delete("__Host-kk-antiforgery", CreateSecureCookieOptions());
            Response.Headers.CacheControl = "no-store";

            return result.Status == OperationResultStatus.Success
                ? Ok(CommandResult(result))
                : NotFound(CommandResult(result));
        }

        [Authorize]
        [HttpGet("csrf-token")]
        public IActionResult GetCsrfToken()
        {
            var tokens = antiforgery.GetAndStoreTokens(HttpContext);

            Response.Headers["X-CSRF-TOKEN"] = tokens.RequestToken ?? string.Empty;
            Response.Headers.CacheControl = "no-store";

            return Ok(new
            {
                message = "CSRF token generated successfully."
            });
        }
        private void SetRefreshCookie(string refreshToken)
        {
            Response.Cookies.Append(RefreshCookieName, refreshToken, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.None,
                Path = "/",
                IsEssential = true,
                Expires = DateTimeOffset.UtcNow.Add(RefreshTokenLifetime)
            });
        }

        private void ClearRefreshCookie()
        {
            Response.Cookies.Delete(RefreshCookieName, CreateSecureCookieOptions());
        }

        private static CookieOptions CreateSecureCookieOptions() => new()
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.None,
            Path = "/",
            IsEssential = true
        };

        private void IssueCsrfRequestToken()
        {
            var tokens = antiforgery.GetAndStoreTokens(HttpContext);
            Response.Headers[CsrfHeaderName] = tokens.RequestToken ?? string.Empty;
        }

        private static string CreateRefreshToken()
        {
            return WebEncoders.Base64UrlEncode(RandomNumberGenerator.GetBytes(32));
        }

        private string GetDeviceDescription()
        {
            var parser = Parser.GetDefault();
            var userAgent = Request.Headers.UserAgent.ToString();
            if (string.IsNullOrWhiteSpace(userAgent))
            {
                return "Unknown device";
            }

            var info = parser.Parse(userAgent);
            var description = $"{info.Device.Family}/{info.OS.Family} {info.OS.Major}.{info.OS.Minor} - {info.UA.Family}";
            return description.Length <= 100 ? description : description[..100];
        }
    }
}
