using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OrderManagement.Application.Interfaces;
using OrderManagement.Infraestructure.Persistence;
using OrderManagement.Infraestructure.Security;

namespace OrderManagement.Infraestructure
{
    public static class DependencyInjection
    {
        public static void AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddSingleton<IOrderRepository, OrderRepository>();
            services.AddScoped<IPasswordHasher, AspNetPasswordHasher>();
            services.Configure<JwtSettings>(
    configuration.GetSection("JwtSettings")
);

            services.AddScoped<ITokenService, JwtTokenService>();
        }
    }
}
