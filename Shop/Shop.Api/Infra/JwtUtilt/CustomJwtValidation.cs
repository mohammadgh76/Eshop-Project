using Common.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.JsonWebTokens;
using Shop.Presentation.Facade.User;
using System.IdentityModel.Tokens.Jwt;

namespace Shop.Api.Infra.JwtUtilt
{
    public class CustomJwtValidation
    {
        private readonly IUserFacade userFacade;

        public CustomJwtValidation(IUserFacade userFacade)
        {
            this.userFacade = userFacade;
        }

        //public async Task validate(TokenValidatedContext tokenValidatedContext)
        //{
        //    var userId = tokenValidatedContext.Principal.GetUserId();
        //    var token = tokenValidatedContext.Request.Headers.Authorization.ToString().Replace("Bearer","");

        //    var dataBaseToken = await userFacade.GetUserTokenDto(token);
        //    if (dataBaseToken == null)
        //    {
        //        tokenValidatedContext.Fail("Token Not Found");
        //        return;
        //    }

        //    var user = await userFacade.GetById(dataBaseToken.UserID);
        //    if (user == null || user.IsActive == false)
        //    {
        //        tokenValidatedContext.Fail("User Not Found Or InActive");
        //        return ;
        //    }
        //}


public async Task validate(TokenValidatedContext context)
{
    string? rawToken = context.SecurityToken switch
    {
        JwtSecurityToken jwt => jwt.RawData,

        JsonWebToken jwt => jwt.EncodedToken,

        _ => null
    };

    if (string.IsNullOrWhiteSpace(rawToken))
    {
        context.Fail("Invalid token format.");
        return;
    }

    var databaseToken = await userFacade.GetUserTokenDto(rawToken);

    if (databaseToken == null || databaseToken.IsRevoked)
    {
        context.Fail("Token not found or revoked.");
        return;
    }

    var user = await userFacade.GetById(databaseToken.UserID);

    if (user == null || !user.IsActive)
    {
        context.Fail("User not found or inactive.");
        return;
    }
}
    }
}
