using AnimalManagment.Application.Interfaces;
using AnimalManagment.Domain.Entities;
using AnimalManagment.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AnimalManagment.Infrastructure.Repositories
{
    public class EnumTranslationRepository : IEnumTranslationRepository
    {
        private readonly AnimalDbContext _context;

        public EnumTranslationRepository(AnimalDbContext context)
        {
            _context = context;
        }

        public async Task<List<EnumTranslation>> GetByEnumKeyAndLangCodeAsync(
            int enumKey,
            int langCode)
        {
            return await _context.EnumTranslations
                .Where(e => e.EnumKey == enumKey && e.LangCode == langCode)
                .OrderBy(e => e.Value)
                .ToListAsync();
        }
    }
}