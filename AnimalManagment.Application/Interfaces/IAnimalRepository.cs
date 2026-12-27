using AnimalManagment.Application.DTOs;
using AnimalManagment.Domain.Entities;

namespace AnimalManagment.Application.Interfaces
{
    public interface IAnimalRepository
    {
        Task<Animal?> GetByIdAsync(int id);
        Task<PaginatedList<Animal>> GetAllAsync(AnimalQueryParameters queryParameters);
        Task AddAsync(Animal animal);
        void Update(Animal animal, byte[] rowVersion);
        Task SaveChangesAsync();

    }
}
