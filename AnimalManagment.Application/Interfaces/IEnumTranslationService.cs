using AnimalManagment.Application.DTOs;

namespace AnimalManagment.Application.Interfaces
{
    public interface IEnumTranslationService
    {
        Task<EnumTranslationResponseDto> GetTranslationsAsync(int langCode);
    }
}
