using EComPay.Application.Abstractions;
using EComPay.Application.UseCases;
using Microsoft.Extensions.DependencyInjection;

namespace EComPay.Application
{
    public static class ApplicationServiceRegistration
    {
        public static IServiceCollection ApplicationModule(this IServiceCollection services)
        {
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<IOrderService, OrderService>();

            return services;
        }
    }
}