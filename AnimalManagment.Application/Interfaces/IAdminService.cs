using AnimalManagment.Application.DTOs;

namespace AnimalManagment.Application.Interfaces
{
    public interface IAdminService
    {
        Task<HttpResponseMessage> ProcessRequestAsync(
            ServiceRequestDto request);

        Task<HttpResponseMessage> RegisterAsync(
            RegisterRequestDto dto);

        Task<HttpResponseMessage> LoginAsync(
            LoginRequestDto dto);

        Task<HttpResponseMessage> GetUsersAsync(string token);

        Task<HttpResponseMessage> GetUserByIdAsync(string id, string token);

        Task<HttpResponseMessage> UpdateUserAsync(
            string id, UpdateUserRequestDto dto, string token);

        Task<HttpResponseMessage> DeleteUserAsync(string id, string token);

        Task<HttpResponseMessage> GetEnumTranslationsAsync(int langCode);
    }
}