using AnimalManagment.Domain.Enums;

namespace AnimalManagment.Application.DTOs
{
    public class ResponseAnimalDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Age { get; set; }
        public double Weight { get; set; }
        public AnimalColor Color { get; set; }
        public AnimalGender Gender { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public byte[] RowVersion { get; set; } = [];
        public string CreatedByUserId { get; set; } = string.Empty;
    }
}
