using AnimalManagment.Application.DTOs;
using AnimalManagment.Application.Interfaces;
using AnimalManagment.Domain.Entities;
using AnimalManagment.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AnimalManagment.Infrastructure.Repositories
{
    public class AnimalRepository : IAnimalRepository
    {
        private readonly AnimalDbContext _context;

        public AnimalRepository(AnimalDbContext context)
        {
            _context = context;
        }

        public async Task<Animal?> GetByIdAsync(int id)
        {
            return await _context.Animals
                 .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<PaginatedList<Animal>> GetAllAsync(AnimalQueryParameters queryParameters)
        {
            var query = _context.Animals
                .Where(a => a.IsActive)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(queryParameters.Name))
            {
                query = query.Where(a =>
                    a.Name.Contains(queryParameters.Name));
            }

            if (queryParameters.Color.HasValue)
            {
                query = query.Where(a =>
                    a.Color == queryParameters.Color.Value);
            }

            if (queryParameters.Gender.HasValue)
            {
                query = query.Where(a =>
                    a.Gender == queryParameters.Gender.Value);
            }

            var totalCount = await query.CountAsync();

            var animals = await query.Skip((queryParameters.PageNumber - 1) * queryParameters.PageSize)
                .Take(queryParameters.PageSize)
                .ToListAsync();

            return new PaginatedList<Animal>(
                animals,
                queryParameters.PageNumber,
                queryParameters.PageSize,
                totalCount
            );
        }

        public async Task AddAsync(Animal animal)
        {
            await _context.Animals
                .AddAsync(animal);
        }

        public void Update(Animal animal, byte[] rowVersion)
        {
            _context.Entry(animal)
                .Property(a => a.RowVersion)
                .OriginalValue = rowVersion;
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
