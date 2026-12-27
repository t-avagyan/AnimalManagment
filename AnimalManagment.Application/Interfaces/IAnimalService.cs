using AnimalManagment.Application.DTOs;

namespace AnimalManagment.Application.Interfaces
{
    public interface IAnimalService
    {
        Task<ResponseAnimalDto> CreateAsync(CreateAnimalDto dto);

        Task<PaginatedList<ResponseAnimalDto>> GetAllAsync(AnimalQueryParameters queryParameters);

        Task<ResponseAnimalDto> GetByIdAsync(int id);

        Task<ResponseAnimalDto> UpdateAsync(int id, UpdateAnimalDto dto);
        Task CloseAsync(int id, CloseAnimalDto dto);
        Task<ResponseAnimalDto> ReopenAsync(int id, byte[] rowVersion);
    }
}
