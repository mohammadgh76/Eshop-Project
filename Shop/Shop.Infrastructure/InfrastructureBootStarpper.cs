using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Shop.Domain.CategoryAgg.CategoryRepo;
using Shop.Domain.CommentAgg.CommentRepo;
using Shop.Domain.OrderAgg.OrderRepo;
using Shop.Domain.ProductAgg.ProductRepo;
using Shop.Domain.RoleAgg.IRoleRepo;
using Shop.Domain.SellerAgg.SellerRepo;
using Shop.Domain.SiteEntites.SiteEntiteisRepo;
using Shop.Domain.UserAgg.UserRepo;
using Shop.Infrastructure.Persistent.Dapper;
using Shop.Infrastructure.Persistent.EF;
using Shop.Infrastructure.Persistent.EF.CategoryAgg;
using Shop.Infrastructure.Persistent.EF.CommentAgg;
using Shop.Infrastructure.Persistent.EF.OrderAgg;
using Shop.Infrastructure.Persistent.EF.ProductAgg;
using Shop.Infrastructure.Persistent.EF.RoleAgg;
using Shop.Infrastructure.Persistent.EF.SellerAgg;
using Shop.Infrastructure.Persistent.EF.SiteEntities;
using Shop.Infrastructure.Persistent.EF.UserAgg;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Infrastructure
{
    public class InfrastructureBootStarpper
    {
        public static void Init(IServiceCollection services, string ConnectionString)
        {
            services.AddTransient<ICategoryRepository, CategoryRepository>();
            services.AddTransient<ICommentRepository, CommentRepository>();
            services.AddTransient<IOrderRepo, OrderRepository>();
            services.AddTransient<IProductRepo, ProductRepositpry>();
            services.AddTransient<ISellerRepo , SellerRepository>();
            services.AddTransient<IRoleRepo, RoleRepository>();
            services.AddTransient<IBannerRepo, BannerRepository>();
            services.AddTransient<ISliderRepo, SliderRepository>();
            services.AddTransient<IUserRepo, UserRepository>();

            services.AddTransient<DapperContext>(_ =>
            {
                return new DapperContext(ConnectionString);
            });
            services.AddDbContext<ShopContext>(option =>
            {
                    option.UseSqlServer(ConnectionString);
            });
        }
    }
}
