using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ProductsAPI.Infra.Data.MongoDB.Contexts;
using ProductsAPI.Infra.Data.MongoDB.Settings;

namespace ProductsAPI.Infra.IoC.Extencions
{
    public static class MongoDBtExtencion
    {
        public static IServiceCollection AddMongoDBConfig(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<MongoDBSettings>(configuration.GetSection("MongoDBSettings"));
            services.AddTransient<MongoDBContext>();

            return services;
        }
    }
}
