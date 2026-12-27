using AnimalManagment.Application.DTOs;
using AnimalManagment.Domain.Entities;
using AutoMapper;

namespace AnimalManagment.Application.Mappings
{
    public class AnimalMappingProfile : Profile
    {
        public AnimalMappingProfile()
        {
            CreateMap<CreateAnimalDto, Animal>();
            CreateMap<Animal, ResponseAnimalDto>();
        }
    }
}
