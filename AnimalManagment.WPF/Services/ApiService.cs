using System.Net.Http;
using System.Net.Http.Headers;

namespace AnimalManagment.WPF.Services
{
    public class ApiService
    {
        private readonly HttpClient _httpClient;

        public ApiService()
        {
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri("https://localhost:7126/")
            };
        }

        public HttpClient Client
        {
            get
            {
                _httpClient.DefaultRequestHeaders.Authorization =
                    string.IsNullOrWhiteSpace(UserSession.Token)
                    ? null
                    : new AuthenticationHeaderValue(
                        "Bearer",
                        UserSession.Token);

                return _httpClient;
            }
        }
    }
}