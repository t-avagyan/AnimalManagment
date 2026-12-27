namespace AnimalManagment.WPF.DTOs
{
    public class AnimalDisplayDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Age { get; set; }
        public double Weight { get; set; }
        public string Color { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public string CreatedByUserId { get; set; } = string.Empty;

    }
}