using AnimalManagment.Domain.Entities;

namespace AnimalManagment.Application.Interfaces
{
    public interface IEnumTranslationRepository
    {
        Task<List<EnumTranslation>> GetByEnumKeyAndLangCodeAsync(
            int enumKey,
            int langCode);
    }
}
