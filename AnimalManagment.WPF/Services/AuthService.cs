using AnimalManagment.WPF.DTOs;
using System.Net.Http;
using System.Net.Http.Json;

namespace AnimalManagment.WPF.Services
{
    public class AuthService
    {
        private readonly HttpClient _httpClient;

        public AuthService()
        {
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri("https://localhost:7126/")
            };
        }

        public async Task<LoginResponseDto?> LoginAsync(LoginRequestDto dto)
        {
            var response = await _httpClient.PostAsJsonAsync(
                "api/admin/login", dto);

            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            return await response.Content.ReadFromJsonAsync<LoginResponseDto>();
        }

        public async Task<bool> RegisterAsync(RegisterRequestDto dto)
        {
            var response = await _httpClient.PostAsJsonAsync(
                "api/admin/register", dto);

            return response.IsSuccessStatusCode;
        }
    }
}