using Microsoft.EntityFrameworkCore;
using Nooshgaah.BL.IRepositories;
using Nooshgaah.BL.IServices;
using Nooshgaah.BL.Services;
using Nooshgaah.DAL;
using Nooshgaah.DAL.Repository;

namespace Nooshgaah.Presentation.IoC
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplicationServices(
            this IServiceCollection services,
            IConfiguration configuration)
        {

            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

            services.AddScoped<IProductRepository, ProductRepository>();
            services.AddScoped<ICartRepository, CartRepository>();
            services.AddScoped<IOtpRepository, OtpRepository>();
            services.AddScoped<IProductRepository, ProductRepository>();
            services.AddScoped<IUserRepository, UserRepository>();


            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<ICartService, CartService>();
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<ISmsService, SmsService>();


            return services;
        }
    }
}
