using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Shop.Domain.CategoryAgg.CategoryRepo;
using Shop.Domain.SellerAgg.SellerRepo;
using Shop.Infrastructure.Persistent.Dapper;
using Shop.Infrastructure.Persistent.EF;
using Shop.Infrastructure.Persistent.EF.CategoryAgg;
using Shop.Infrastructure.Persistent.EF.SellerAgg;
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
            services.AddTransient<ISellerRepo , SellerRepository>();

            // Add Other Class Repositories

            services.AddTransient<DapperContext>(_ =>
            {
                return new DapperContext(ConnectionString);
            });
            services.AddDbContext<ShopContext>(option =>
            {
                option.UseSqlServer();
            });
        }
    }
}
