using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;

namespace Shop.Api.Infra.JwtUtilt
{
    public static class AddJwtAuthenticate
    {
        public static void AddJwtAuthentication(this IServiceCollection services, IConfiguration configuration)
        {
            var signingKey = configuration["JwtConfig:SignInKey"];
            if (string.IsNullOrWhiteSpace(signingKey))
            {
                throw new InvalidOperationException("JwtConfig:SignInKey is not configured.");
            }

            services
                .AddAuthentication(options =>
                {
                    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                    options.DefaultSignInScheme = JwtBearerDefaults.AuthenticationScheme;
                })
                .AddJwtBearer(options =>
                {
                    options.SaveToken = true;
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey)),
                        ValidIssuer = configuration["JwtConfig:Issuer"],
                        ValidAudience = configuration["JwtConfig:Audience"],
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ClockSkew = TimeSpan.Zero
                    };

                    // Keep one event registration. Multiple assignments overwrite
                    // previous handlers and had disabled the database-backed check.
                    options.Events = new JwtBearerEvents
                    {
                        OnTokenValidated = async context =>
                        {
                            var customValidation = context.HttpContext.RequestServices
                                .GetRequiredService<CustomJwtValidation>();
                            await customValidation.validate(context);

                            var claimsIdentity = context.Principal?.Identity as ClaimsIdentity;
                            claimsIdentity?.AddClaim(new Claim(ClaimTypes.NameIdentifier,
                                context.Principal?.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier")?.Value ?? "0"));

                            await Task.CompletedTask;
                        }
                    };
                });
        }

        #region Pervios JWTAuthentication Configs
 
        //    public static void AddJwtAuthentication(this IServiceCollection services, IConfiguration configuration)
        //    {
        //        services.AddAuthentication(option =>
        //        {
        //            option.DefaultSignInScheme = JwtBearerDefaults.AuthenticationScheme;
        //            option.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        //            option.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        //        }).AddJwtBearer(option =>
        //        {
        //            option.SaveToken = true;
        //            option.TokenValidationParameters = new TokenValidationParameters()
        //            {
        //                IssuerSigningKey =
        //                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["JwtConfig:SignInKey"])),
        //                ValidIssuer = configuration["JwtConfig:Issuer"],
        //                ValidAudience = configuration["JwtConfig:Audience"],
        //                ValidateLifetime = true,
        //                ValidateIssuerSigningKey = true,
        //                ValidateIssuer = true,
        //                ValidateAudience = true,
        //                ClockSkew = TimeSpan.Zero,

        //            };
        //            option.Events = new JwtBearerEvents()
        //            {
        //                OnTokenValidated =async context =>
        //                {
        //                    var customValidate = context.HttpContext.RequestServices.GetRequiredService<CustomJwtValidation>();
        //                    await customValidate.validate(context);
        //                }
        //            };

        //            //option.Events = new JwtBearerEvents()
        //            //{
        //            //    OnTokenValidated = async context =>
        //            //    {
        //            //        Console.WriteLine("✅ Token Validated Successfully");
        //            //        var claims = context.Principal?.Claims;
        //            //        foreach (var claim in claims)
        //            //        {
        //            //            Console.WriteLine($"{claim.Type}: {claim.Value}");
        //            //        }

        //            //        var customValidate = context.HttpContext.RequestServices.GetRequiredService<CustomJwtValidation>();
        //            //        await customValidate.validate(context);
        //            //    },
        //            //    OnAuthenticationFailed = context =>
        //            //    {
        //            //        Console.WriteLine($"❌ Authentication Failed: {context.Exception.Message}");
        //            //        return Task.CompletedTask;
        //            //    }
        //            //};

        //            option.Events = new JwtBearerEvents
        //            {
        //                OnTokenValidated = async context =>
        //                {
        //                    var claimsIdentity = context.Principal?.Identity as ClaimsIdentity;
        //                    claimsIdentity?.AddClaim(new Claim(ClaimTypes.NameIdentifier,
        //                        context.Principal?.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier")?.Value ?? "0"));

        //                    await Task.CompletedTask;
        //                }
        //            };

        //        });
        //    }
        //}
        #endregion


    }

}
