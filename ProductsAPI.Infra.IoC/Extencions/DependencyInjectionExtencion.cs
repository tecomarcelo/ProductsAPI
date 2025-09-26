using Microsoft.Extensions.DependencyInjection;
using ProductsAPI.Application.Interfaces.Services;
using ProductsAPI.Application.Interfaces.Stores;
using ProductsAPI.Application.Services;
using ProductsAPI.Domain.Interfaces.Repositories;
using ProductsAPI.Domain.Interfaces.Services;
using ProductsAPI.Domain.Services;
using ProductsAPI.Infra.Data.MongoDB.Stores;
using ProductsAPI.Infra.Data.SqlServer.Repositories;

namespace ProductsAPI.Infra.IoC.Extencions
{
    public static class DependencyInjectionExtencion
    {
        public static IServiceCollection AddDependencyInjectionConfig(this IServiceCollection services)
        {
            services.AddTransient<IProductsAppService, ProductsAppServices>();
            services.AddTransient<IProductDomainService, ProductDomainService>();
            services.AddTransient<IProductStore, ProductStore>();
            services.AddTransient<IUnitOfWork, UnitOfWork>();

            return services;
        }
    }    
}
