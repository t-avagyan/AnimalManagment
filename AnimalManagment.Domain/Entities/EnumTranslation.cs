namespace AnimalManagment.Domain.Entities
{
    public class EnumTranslation
    {
        public int Id { get; set; }
        public int EnumKey {  get; set; } // 1-AnimalColor, 2-AnimalGender
        public int Value { get; set; }
        public int LangCode {  get; set; } // 1-armenian, 2-english, 3-russian
        public string Translation { get; set; } = string.Empty;

    }
}
