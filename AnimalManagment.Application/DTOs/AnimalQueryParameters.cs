using AnimalManagment.Domain.Enums;

namespace AnimalManagment.Application.DTOs
{
    public class AnimalQueryParameters : PaginationParameters
    {
        public string? Name {  get; set; }
        public AnimalColor? Color { get; set; }
        public AnimalGender? Gender { get; set; }
    }
}
