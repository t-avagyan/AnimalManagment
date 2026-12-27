using AnimalManagment.Domain.Enums;

namespace AnimalManagment.WPF.DTOs
{
    public class UpdateAnimalDto
    {
        public string Name { get; set; } = string.Empty;
        public int Age { get; set; }
        public double Weight { get; set; }
        public AnimalColor Color { get; set; }
        public AnimalGender Gender { get; set; }
        public byte[] RowVersion { get; set; } = [];
    }
}