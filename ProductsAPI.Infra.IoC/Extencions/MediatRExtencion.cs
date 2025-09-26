using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace ProductsAPI.Infra.IoC.Extencions
{
    public static class MediatRExtencion
    {
        public static IServiceCollection AddMediatRConfig(this IServiceCollection services)
        {
            services.AddMediatR(AppDomain.CurrentDomain.GetAssemblies());

            return services;
        }
    }
}
