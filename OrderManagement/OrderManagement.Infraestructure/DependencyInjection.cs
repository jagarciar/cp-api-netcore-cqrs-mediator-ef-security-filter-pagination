using Microsoft.Extensions.DependencyInjection;
using OrderManagement.Application.Interfaces;
using OrderManagement.Infraestructure.Persistence;
using OrderManagement.Infraestructure.Security;

namespace OrderManagement.Infraestructure
{
    public static class DependencyInjection
    {
        public static void AddInfrastructure(this IServiceCollection services)
        {
            services.AddSingleton<IOrderRepository, OrderRepository>();
            services.AddScoped<IPasswordHasher, AspNetPasswordHasher>();
        }
    }
}
