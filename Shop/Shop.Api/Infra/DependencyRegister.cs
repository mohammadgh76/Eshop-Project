using Shop.Api.Infra.JwtUtilt;

namespace Shop.Api.Infra
{
    public static class DependencyRegister
    {
        public static void RegisterApiDependency(this IServiceCollection service)
        {
            service.AddAutoMapper(typeof(MapperProfile).Assembly);
            service.AddTransient<CustomJwtValidation>();

            #region Future External Services And Critical Steps For Production Enviorment

            //service.AddHttpClient<IZibalService, ZibalService>();
            //service.AddMemoryCache();
            ////load general configuration from appsettings.json
            //service.Configure<IpRateLimitOptions>(configuration.GetSection("IpRateLimiting"));
            ////load ip rules from appsettings.json
            //service.Configure<IpRateLimitPolicies>(configuration.GetSection("IpRateLimitPolicies"));
            //// inject counter and rules stores
            //service.AddInMemoryRateLimiting();
            //service.AddSingleton<IRateLimitConfiguration, RateLimitConfiguration>();
            #endregion
        }
    }
}
