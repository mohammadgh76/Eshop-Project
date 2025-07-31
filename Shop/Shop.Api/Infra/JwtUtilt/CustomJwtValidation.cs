using Common.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Shop.Presentation.Facade.User;

namespace Shop.Api.Infra.JwtUtilt
{
    public class CustomJwtValidation
    {
        private readonly IUserFacade userFacade;

        public CustomJwtValidation(IUserFacade userFacade)
        {
            this.userFacade = userFacade;
        }

        public async Task validate(TokenValidatedContext tokenValidatedContext)
        {
            var userId = tokenValidatedContext.Principal.GetUserId();
            var token = tokenValidatedContext.Request.Headers.Authorization.ToString().Replace("Bearer","");

            var dataBaseToken = await userFacade.GetUserTokenDto(token);
            if (dataBaseToken == null)
            {
                tokenValidatedContext.Fail("Token Not Found");
                return;
            }

            var user = await userFacade.GetById(dataBaseToken.UserID);
            if (user == null || user.IsActive == false)
            {
                tokenValidatedContext.Fail("User Not Found Or InActive");
                return ;
            }
        }
    }
}
