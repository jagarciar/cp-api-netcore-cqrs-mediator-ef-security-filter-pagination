using Microsoft.Extensions.DependencyInjection;
using OrderManagement.Application.Profiles;

namespace OrderManagement.Application
{
    public static class DependencyInjection
    {
        public static void AddApplication(this IServiceCollection services)
        {
            services.AddAutoMapper(cfg => { }, typeof(OrderProfile));
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly));
        }
    }
}
