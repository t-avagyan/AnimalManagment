using System.ComponentModel.DataAnnotations;

namespace AnimalManagment.Application.DTOs;

public class UpdateUserRequestDto
{
    [Required]
    [RegularExpression(@"^[a-zA-Z0-9_]{4,20}$",
        ErrorMessage = "Username must contain 4-20 characters, letters, numbers or underscore.")]
    public string UserName { get; set; } = string.Empty;

    [Required]
    [EmailAddress(ErrorMessage = "Invalid email address.")]
    public string Email { get; set; } = string.Empty;

    [RegularExpression(@"^\+[1-9]\d{7,14}$",
        ErrorMessage = "Invalid phone number.")]
    public string? PhoneNumber { get; set; }
}