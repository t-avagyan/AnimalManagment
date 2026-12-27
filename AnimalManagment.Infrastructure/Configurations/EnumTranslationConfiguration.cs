using AnimalManagment.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AnimalManagment.Infrastructure.Configurations
{
    public class EnumTranslationConfiguration : IEntityTypeConfiguration<EnumTranslation>
    {
        public void Configure(EntityTypeBuilder<EnumTranslation> builder)
        {
            builder.HasData(
                // AnimalColor: EnumKey = 1
                // White = 1
                new EnumTranslation { Id = 1, EnumKey = 1, Value = 1, LangCode = 1, Translation = "Սպիտակ" },
                new EnumTranslation { Id = 2, EnumKey = 1, Value = 1, LangCode = 2, Translation = "White" },
                new EnumTranslation { Id = 3, EnumKey = 1, Value = 1, LangCode = 3, Translation = "Белый" },

                // Black = 2
                new EnumTranslation { Id = 4, EnumKey = 1, Value = 2, LangCode = 1, Translation = "Սև" },
                new EnumTranslation { Id = 5, EnumKey = 1, Value = 2, LangCode = 2, Translation = "Black" },
                new EnumTranslation { Id = 6, EnumKey = 1, Value = 2, LangCode = 3, Translation = "Чёрный" },

                // Brown = 3
                new EnumTranslation { Id = 7, EnumKey = 1, Value = 3, LangCode = 1, Translation = "Շագանակագույն" },
                new EnumTranslation { Id = 8, EnumKey = 1, Value = 3, LangCode = 2, Translation = "Brown" },
                new EnumTranslation { Id = 9, EnumKey = 1, Value = 3, LangCode = 3, Translation = "Коричневый" },

                // Gray = 4
                new EnumTranslation { Id = 10, EnumKey = 1, Value = 4, LangCode = 1, Translation = "Մոխրագույն" },
                new EnumTranslation { Id = 11, EnumKey = 1, Value = 4, LangCode = 2, Translation = "Gray" },
                new EnumTranslation { Id = 12, EnumKey = 1, Value = 4, LangCode = 3, Translation = "Серый" },

                // AnimalGender: EnumKey = 2
                // Male = 1
                new EnumTranslation { Id = 13, EnumKey = 2, Value = 1, LangCode = 1, Translation = "Արու" },
                new EnumTranslation { Id = 14, EnumKey = 2, Value = 1, LangCode = 2, Translation = "Male" },
                new EnumTranslation { Id = 15, EnumKey = 2, Value = 1, LangCode = 3, Translation = "Самец" },

                // Female = 2
                new EnumTranslation { Id = 16, EnumKey = 2, Value = 2, LangCode = 1, Translation = "Էգ" },
                new EnumTranslation { Id = 17, EnumKey = 2, Value = 2, LangCode = 2, Translation = "Female" },
                new EnumTranslation { Id = 18, EnumKey = 2, Value = 2, LangCode = 3, Translation = "Самка" }
            );
        }
    }
}
