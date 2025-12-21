using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Shop.Application._Utilities;
using Shop.Application.Category.Create;
using Shop.Application.Category.Services;
using Shop.Application.Product.Services;
using Shop.Application.Seller.Services;
using Shop.Application.User.Services;
using Shop.Domain.CategoryAgg.CategoryDomainServices;
using Shop.Domain.ProductAgg.ProductServices;
using Shop.Domain.SellerAgg.SellerDomainServices;
using Shop.Domain.UserAgg.Services;
using Shop.Presentation.Facade;
using Shop.Query.Category.GetById;
using System.ComponentModel.Design;

namespace Shop.Config
{
    public static class ShopBootStaraper
    {
        public static void RegisterShopDependency(this IServiceCollection services, string ConnectoinString)
        {
            Infrastructure.InfrastructureBootStarpper.Init(services,ConnectoinString);

            services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(typeof(Directories).Assembly));
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(typeof(GetCategoryByIdQuery).Assembly));
            services.AddValidatorsFromAssembly(typeof(CreateCategoryCommandValidator).Assembly);

            services.AddTransient<IDomainUserService, DomainUserServices>();
            services.AddTransient<IProductDomainService, ProductDomainServices>();
            services.AddTransient<ISellerDomainService, ISellerDomainServices>();
            services.AddTransient<ICategoryDomainServices, CategoryDomainServices>();
            services.FacdeDI();
        }
    }
}
