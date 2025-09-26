using Microsoft.OpenApi.Models;
using System.Reflection;

namespace ProductsAPI.Services.Extensions
{
    public static class SwaggerDocExtension
    {
        public static IServiceCollection AddSwaggerDoc(this IServiceCollection services)
        {
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1",
                new OpenApiInfo
                {
                    Title = "ProductsAPI - Products Informática",
                    Description = "API para controle de produtos - Curso C# Avançado Formação Arquiteto",
                    Version = "v1",
                    Contact = new OpenApiContact
                    {
                        Name = "Products Informática",
                        Email = "tecomarcelo@teste.com.br",
                        Url = new Uri("http://www.teste.com.br")
                    }
                });

                var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);

                options.IncludeXmlComments(xmlPath);
            });

            return services;
        }

        public static IApplicationBuilder ProductSwaggerDoc(this IApplicationBuilder app)
        {
            app.UseSwagger();
            app.UseSwaggerUI(options =>
            {
                options.SwaggerEndpoint("/swagger/v1/swagger.json", "ProductsAPI");
            });

            return app;
        }
    }
}
