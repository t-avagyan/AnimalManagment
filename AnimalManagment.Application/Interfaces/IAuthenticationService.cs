using AnimalManagment.Application.DTOs;

namespace AnimalManagment.Application.Interfaces
{
    public interface IAuthenticationService
    {
        Task<AuthResponseDto> RegisterAsync(RegisterRequestDto request);

        Task<AuthResponseDto?> LoginAsync(LoginRequestDto dto);
    }
}
