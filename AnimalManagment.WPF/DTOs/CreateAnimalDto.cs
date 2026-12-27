using AnimalManagment.Domain.Enums;

namespace AnimalManagment.WPF.DTOs
{
    public class CreateAnimalDto
    {
        public string Name { get; set; } = string.Empty;
        public int Age { get; set; }
        public double Weight { get; set; }
        public AnimalColor Color { get; set; }
        public AnimalGender Gender { get; set; }
    }
}