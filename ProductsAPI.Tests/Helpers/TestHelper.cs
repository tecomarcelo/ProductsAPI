using Bogus;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Identity.Client;
using Microsoft.VisualStudio.TestPlatform.TestHost;
using Newtonsoft.Json;
using ProductsAPI.Application.Models.Commands;
using ProductsAPI.Tests.Helpers;
using System.Net.Http.Headers;
using System.Text;

namespace ProductsAPI.Tests.Helpers
{
    public static class TestHelper
    {
        /// <summary>
        /// Método para criar um client http da api de produtos
        /// </summary>

        public static HttpClient CreateClient
        {
            get
            {
                // pegar o token de autenticação
                var authService = new AuthService();
                var accessToken = authService
                    .GetBearerTokenAsync("marcelo@teste.com", "Teste123.")
                    .GetAwaiter()
                    .GetResult();
                
                var auth = new AuthenticationHeaderValue("Bearer", accessToken.ToString());

                var client = new WebApplicationFactory<Program>().CreateClient();
                client.DefaultRequestHeaders.Authorization = auth;

                return client;
            }
        }

        /// <summary>
        /// Método para serializar o conteudo da requisição que será enviada para um serviço
        /// </summary>
        public static StringContent CreateContent<TRequest>(TRequest request)
            => new StringContent(JsonConvert.SerializeObject(request),
                Encoding.UTF8, "application/json");

        /// <summary>
        /// Método para deserializar o retorno obtido pela execução de um serviço
        /// </summary>
        public static TResponse ReadResponse<TResponse>(HttpResponseMessage message)
            => JsonConvert.DeserializeObject<TResponse>(message.Content.ReadAsStringAsync().Result);

    }

    
}
