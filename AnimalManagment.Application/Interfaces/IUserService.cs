using AnimalManagment.Application.DTOs;

namespace AnimalManagment.Application.Interfaces
{
    public interface IUserService
    {
        Task<List<UserResponseDto>> GetAllAsync();

        Task<UserResponseDto> GetByIdAsync(string id);

        Task<UserResponseDto> UpdateAsync(
            string id,
            UpdateUserRequestDto dto);

        Task DeleteAsync(string id);
    }
}