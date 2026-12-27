using AnimalManagment.Domain.Enums;

namespace AnimalManagment.Application.DTOs
{
    public class ServiceRequestDto
    {

        public RequestType RequestType { get; set; }
        public int? AnimalId { get; set; }
        public CreateAnimalDto? CreateAnimal { get; set; }
        public UpdateAnimalDto? UpdateAnimal { get; set; }
        public CloseAnimalDto? CloseAnimal { get; set; }
        public AnimalQueryParameters? QueryParameters { get; set; }
        public string? CreatedByUserId { get; set; }

    }
}
