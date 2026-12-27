using AnimalManagment.Application.DTOs;
using AnimalManagment.Application.Interfaces;

namespace AnimalManagment.Application.Services
{
    public class EnumTranslationService : IEnumTranslationService
    {
        private readonly IEnumTranslationRepository _repository;

        private const int AnimalColorKey = 1;
        private const int AnimalGenderKey = 2;

        public EnumTranslationService(IEnumTranslationRepository repository)
        {
            _repository = repository;
        }

        public async Task<EnumTranslationResponseDto> GetTranslationsAsync(int langCode)
        {
            if (langCode < 1 || langCode > 3)
                throw new ArgumentException("Invalid language code.");

            var colors = await _repository.GetByEnumKeyAndLangCodeAsync(
                AnimalColorKey, langCode);

            var genders = await _repository.GetByEnumKeyAndLangCodeAsync(
                AnimalGenderKey, langCode);

            return new EnumTranslationResponseDto
            {
                Colors = colors.Select(c => new EnumTranslationItemDto
                {
                    Value = c.Value,
                    Translation = c.Translation
                }).ToList(),

                Genders = genders.Select(g => new EnumTranslationItemDto
                {
                    Value = g.Value,
                    Translation = g.Translation
                }).ToList()
            };
        }
    }
}