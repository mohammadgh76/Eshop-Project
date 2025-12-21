using Common.AspNetCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Shop.Domain.RoleAgg.Enums;
using Shop.Presentation.Facade.Role;
using Shop.Presentation.Facade.User;
using System.Runtime.CompilerServices;

namespace Shop.Api
{
    public class CustomPerrmissinChecker : Attribute, IAsyncAuthorizationFilter
    {
        private IUserFacade _userFacade;
        private IRoleFacade _roleFacade;
        private readonly Permission _permission;

        public CustomPerrmissinChecker(Permission permission)
        {
            _permission = permission;
        }
        public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
            if (HasAllowAnonymous(context))
                return;

            _userFacade = context.HttpContext.RequestServices.GetRequiredService<IUserFacade>();
            _roleFacade = context.HttpContext.RequestServices.GetRequiredService<IRoleFacade>();
            if (context.HttpContext.User.Identity.IsAuthenticated)
            {
                if (await UserHasPermission(context) == false)
                {
                    context.Result = new ForbidResult();
                }
            }
            else
            {
                context.Result = new UnauthorizedObjectResult("Unauthorize from code");
            }
        }

        private bool HasAllowAnonymous(AuthorizationFilterContext context)
        {
            var metaData = context.ActionDescriptor.EndpointMetadata.OfType<dynamic>().ToList();
            bool hasAllowAnonymous = false;
            foreach (var f in metaData)
            {
                try
                {
                    hasAllowAnonymous = f.TypeId.Name == "AllowAnonymousAttribute";
                    if (hasAllowAnonymous)
                        break;
                }
                catch
                {
                    // ignored
                }
            }

            return hasAllowAnonymous;
        }
        private async Task<bool> UserHasPermission(AuthorizationFilterContext context)
        {
            var user = await _userFacade.GetById(context.HttpContext.User.GetUserId());
            if (user == null)
                return false;

            var roleIds = user.Roles.Select(r => r.RoleId);
            var roles = await _roleFacade.GetRoles();
            var userRoles = roles.Where(r => roleIds.Contains(r.Id));

            return userRoles.Any(r => r.Permissions.Contains(_permission));
        }
    }
}
