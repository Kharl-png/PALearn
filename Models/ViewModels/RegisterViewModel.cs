using System.ComponentModel.DataAnnotations;

namespace PALearn.Models.ViewModels;

public class RegisterViewModel
{
    [Required(ErrorMessage = "Please enter a username.")]
    [StringLength(30, MinimumLength = 3, ErrorMessage = "Username must be between 3 and 30 characters.")]
    [RegularExpression(@"^[A-Za-z0-9._-]+$",
        ErrorMessage = "Username can only contain letters, numbers, dots, dashes, and underscores.")]
    public string UserName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter your PUP webmail.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter a password.")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Password must be at least 8 characters.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please confirm your password.")]
    [DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "The passwords do not match.")]
    public string ConfirmPassword { get; set; } = string.Empty;

    [StringLength(100, ErrorMessage = "Course cannot exceed 100 characters.")]
    public string? Course { get; set; }

    [Range(1, 6, ErrorMessage = "Year level must be between 1 and 6.")]
    public byte? YearLevel { get; set; }

    [StringLength(50, ErrorMessage = "Section cannot exceed 50 characters.")]
    public string? Section { get; set; }

    [StringLength(20)]
    public string? Gender { get; set; }

    [Range(1.0, 5.0, ErrorMessage = "GPA must be between 1.0 and 5.0.")]
    public decimal? Gpa { get; set; }

    [StringLength(1000, ErrorMessage = "Your introduction cannot exceed 1000 characters.")]
    public string? Bio { get; set; }

    public IFormFile? VerificationFile { get; set; }

    [Range(typeof(bool), "true", "true",
        ErrorMessage = "You must accept the Terms & Conditions and the Privacy Policy.")]
    public bool AcceptTerms { get; set; }
}