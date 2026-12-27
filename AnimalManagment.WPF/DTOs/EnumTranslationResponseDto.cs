namespace AnimalManagment.WPF.DTOs
{
    public class EnumTranslationResponseDto
    {
        public List<EnumTranslationItemDto> Colors { get; set; } = new();

        public List<EnumTranslationItemDto> Genders { get; set; } = new();
    }
}