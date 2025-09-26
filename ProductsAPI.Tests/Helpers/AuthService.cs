using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace ProductsAPI.Tests.Helpers
{
    public class AuthService
    {
        private readonly HttpClient _httpClient;

        public AuthService()
        {
            // URL fixa da sua API
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri("http://localhost:5218")
            };
        }

        public async Task<string?> GetBearerTokenAsync(string username, string password)
        {
            var loginRequest = new LoginRequestDto
            {
                Email = username,
                Password = password
            };

            var response = await _httpClient.PostAsJsonAsync("/api/auth/login", loginRequest);

            response.EnsureSuccessStatusCode();

            var loginResponse = await response.Content.ReadFromJsonAsync<LoginResponseDto>();

            return loginResponse?.AccessToken;
        }
    }

    public class LoginRequestDto
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class LoginResponseDto
    {
        public string AccessToken { get; set; } = string.Empty;
    }
}

