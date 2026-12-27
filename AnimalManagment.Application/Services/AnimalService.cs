using AnimalManagment.Application.DTOs;
using AnimalManagment.Application.Exceptions;
using AnimalManagment.Application.Interfaces;
using AnimalManagment.Domain.Entities;
using AutoMapper;

namespace AnimalManagment.Application.Services
{
    public class AnimalService : IAnimalService
    {
        private readonly IAnimalRepository _repository;
        private readonly IMapper _mapper;

        public AnimalService(IAnimalRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<ResponseAnimalDto> CreateAsync(CreateAnimalDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
            {
                throw new ValidationException("Animal name is required");
            }

            if (dto.Age < 0 ||
                dto.Age > 600 ||
                dto.Weight <= 0 ||
                !Enum.IsDefined(dto.Color) ||
                !Enum.IsDefined(dto.Gender))
            {
                throw new ValidationException("Invalid parameter given to creating animal");
            }

            if (string.IsNullOrWhiteSpace(dto.CreatedByUserId))
            {
                throw new ValidationException("CreatedByUserId is required");
            }

            var animal = _mapper.Map<Animal>(dto);

            animal.CreatedByUserId = dto.CreatedByUserId;

            await _repository.AddAsync(animal);

            await _repository.SaveChangesAsync();

            return _mapper.Map<ResponseAnimalDto>(animal);
        }

        public async Task<ResponseAnimalDto> GetByIdAsync(int id)
        {
            var animal = await _repository.GetByIdAsync(id);

            if (animal is null)
            {
                throw new NotFoundException($"Animal with ID {id} was not found.");
            }

            return _mapper.Map<ResponseAnimalDto>(animal);
        }

        public async Task<PaginatedList<ResponseAnimalDto>> GetAllAsync(AnimalQueryParameters queryParameters)
        {
            var animals = await _repository.GetAllAsync(queryParameters);

            var animalDtos = _mapper.Map<List<ResponseAnimalDto>>(animals.Items);

            return new PaginatedList<ResponseAnimalDto>(
                animalDtos,
                animals.PageNumber,
                animals.PageSize,
                animals.TotalCount);

        }

        public async Task<ResponseAnimalDto> UpdateAsync(int id, UpdateAnimalDto dto)
        {
            if (dto.Age < 0 || dto.Weight <= 0 || !Enum.IsDefined(dto.Color) || !Enum.IsDefined(dto.Gender))
            {
                throw new ValidationException("Invalid parameter given to updating animal");
            }

            var animal = await _repository.GetByIdAsync(id);

            if (animal is null)
                throw new NotFoundException($"Animal with ID {id} was not found.");

            animal.Update(
                dto.Name,
                dto.Age,
                dto.Weight,
                dto.Color,
                dto.Gender);

            _repository.Update(animal, dto.RowVersion);

            await _repository.SaveChangesAsync();

            return _mapper.Map<ResponseAnimalDto>(animal);
        }

        public async Task CloseAsync(int id, CloseAnimalDto dto)
        {
            var animal = await _repository.GetByIdAsync(id);

            if (animal is null)
            {
                throw new NotFoundException($"Animal with ID {id} was not found.");
            }

            if (!animal.IsActive)
            {
                throw new BusinessRuleException("Animal is not active.");
            }

            animal.Close();

            _repository.Update(animal, dto.RowVersion);

            await _repository.SaveChangesAsync();
        }

        public async Task<ResponseAnimalDto> ReopenAsync(int id, byte[] rowVersion)
        {
            var animal = await _repository.GetByIdAsync(id);

            if (animal is null)
                throw new NotFoundException($"Animal with ID {id} was not found.");

            animal.Reopen();

            _repository.Update(animal, rowVersion);

            await _repository.SaveChangesAsync();

            return _mapper.Map<ResponseAnimalDto>(animal);
        }
    }
}
