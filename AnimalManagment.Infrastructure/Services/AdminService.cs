using AnimalManagment.Application.DTOs;
using AnimalManagment.Application.Interfaces;
using AnimalManagment.Domain.Enums;
using System.ComponentModel.DataAnnotations;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace AnimalManagment.Infrastructure.Services
{
    public class AdminService : IAdminService
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public AdminService(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        private HttpRequestMessage CreateAuthorizedRequest(
            HttpMethod method, string url, string token)
        {
            var request = new HttpRequestMessage(method, url);

            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            return request;
        }

        public async Task<HttpResponseMessage> ProcessRequestAsync(
            ServiceRequestDto request)
        {
            var client = _httpClientFactory.CreateClient("AnimalApi");

            switch (request.RequestType)
            {
                case RequestType.GetAnimals:
                    var query = request.QueryParameters;

                    var queryString = query == null
                        ? string.Empty
                        : $"?PageNumber={query.PageNumber}" +
                          $"&PageSize={query.PageSize}" +
                          $"&Name={Uri.EscapeDataString(query.Name ?? string.Empty)}" +
                          $"&Color={query.Color}" +
                          $"&Gender={query.Gender}";

                    return await client.GetAsync($"api/animals{queryString}");

                case RequestType.GetAnimalById:
                    return await client.GetAsync(
                        $"api/animals/{request.AnimalId}");

                case RequestType.AddAnimal:
                    var animalDto = new
                    {
                        request.CreateAnimal!.Name,
                        request.CreateAnimal.Age,
                        request.CreateAnimal.Weight,
                        request.CreateAnimal.Color,
                        request.CreateAnimal.Gender,
                        request.CreatedByUserId
                    };

                    return await client.PostAsJsonAsync(
                        "api/animals",
                        animalDto);

                case RequestType.UpdateAnimal:
                    return await client.PutAsJsonAsync(
                        $"api/animals/{request.AnimalId}",
                        request.UpdateAnimal);

                case RequestType.CloseAnimal:
                    return await client.PatchAsJsonAsync(
                        $"api/animals/{request.AnimalId}/close",
                        request.CloseAnimal);

                case RequestType.ReopenAnimal:
                    return await client.PatchAsJsonAsync(
                        $"api/animals/{request.AnimalId}/reopen",
                        request.CloseAnimal);

                default:
                    throw new ValidationException("Invalid request type.");
            }
        }

        public async Task<HttpResponseMessage> RegisterAsync(
            RegisterRequestDto dto)
        {
            var client = _httpClientFactory.CreateClient("UserApi");

            return await client.PostAsJsonAsync(
                "api/authentication/register",
                dto);
        }

        public async Task<HttpResponseMessage> LoginAsync(
            LoginRequestDto dto)
        {
            var client = _httpClientFactory.CreateClient("UserApi");

            return await client.PostAsJsonAsync(
                "api/authentication/login",
                dto);
        }

        public async Task<HttpResponseMessage> GetUsersAsync(string token)
        {
            var client = _httpClientFactory.CreateClient("UserApi");

            var request = CreateAuthorizedRequest(
                HttpMethod.Get,
                "api/users",
                token);

            return await client.SendAsync(request);
        }

        public async Task<HttpResponseMessage> GetUserByIdAsync(
            string id,
            string token)
        {
            var client = _httpClientFactory.CreateClient("UserApi");

            var request = CreateAuthorizedRequest(
                HttpMethod.Get,
                $"api/users/{id}",
                token);

            return await client.SendAsync(request);
        }

        public async Task<HttpResponseMessage> UpdateUserAsync(
            string id,
            UpdateUserRequestDto dto,
            string token)
        {
            var client = _httpClientFactory.CreateClient("UserApi");

            var request = CreateAuthorizedRequest(
                HttpMethod.Put,
                $"api/users/{id}",
                token);

            request.Content = JsonContent.Create(dto);

            return await client.SendAsync(request);
        }

        public async Task<HttpResponseMessage> DeleteUserAsync(
            string id,
            string token)
        {
            var client = _httpClientFactory.CreateClient("UserApi");

            var request = CreateAuthorizedRequest(
                HttpMethod.Delete,
                $"api/users/{id}",
                token);

            return await client.SendAsync(request);
        }

        public async Task<HttpResponseMessage> GetEnumTranslationsAsync(int langCode)
        {
            var client = _httpClientFactory.CreateClient("EnumTranslationApi");

            return await client.GetAsync(
                $"api/enum-translations?langCode={langCode}");
        }
    }
}