using Microsoft.Extensions.DependencyInjection;
using Shop.Presentation.Facade.Category;
using Shop.Presentation.Facade.Comment;
using Shop.Presentation.Facade.Order;
using Shop.Presentation.Facade.Product;
using Shop.Presentation.Facade.Role;
using Shop.Presentation.Facade.Seller;
using Shop.Presentation.Facade.SiteEntities.Banner;
using Shop.Presentation.Facade.SiteEntities.Slider;
using Shop.Presentation.Facade.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Presentation.Facade
{
    public static class FacadeBootStarpper
    {
        public static void FacdeDI(this IServiceCollection services)
        {
            services.AddScoped<ICategoryFacade, CategoryFacade>();
            services.AddScoped<ICommentFacade, CommentFacade>();
            services.AddScoped<IOrderFacade, OrderFacade>();
            services.AddScoped<IProductFacade, ProductFacade>();
            services.AddScoped<IRoleFacade, RolesFacade>();
            services.AddScoped<ISellerFacade, SellerFacade>();
            services.AddScoped<IBannerFacade, BannerFacade>();
            services.AddScoped<IUserFacade, UserFacade>();
            services.AddScoped<IUserAdressFacade, UserAdressFacade>();
            services.AddScoped<ISliderFacade, SliderFacade>();
        }
    }
}
