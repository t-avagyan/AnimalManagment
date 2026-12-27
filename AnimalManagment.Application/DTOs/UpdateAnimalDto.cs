using AnimalManagment.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace AnimalManagment.Application.DTOs
{
    public class UpdateAnimalDto
    {
        [Required, StringLength(100, MinimumLength =2)]
        public string Name { get; set; } = string.Empty;

        [Required, Range(0, 600)]
        public int Age { get; set; }

        [Required, Range(0.01, double.MaxValue)]
        public double Weight { get; set; }

        [Required]
        [EnumDataType(typeof(AnimalColor))]
        public AnimalColor Color { get; set; }

        [Required]
        [EnumDataType(typeof(AnimalGender))]
        public AnimalGender Gender { get; set; }

        [Required]
        public byte[] RowVersion { get; set; } = Array.Empty<byte>();

    }
}
