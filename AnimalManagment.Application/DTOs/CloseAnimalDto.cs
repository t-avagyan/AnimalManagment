using System.ComponentModel.DataAnnotations;

namespace AnimalManagment.Application.DTOs
{
    public class CloseAnimalDto
    {
        [Required]
        public byte[] RowVersion { get; set; } = Array.Empty<byte>();
    }
}
