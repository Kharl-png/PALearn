using System.ComponentModel.DataAnnotations;

namespace PALearn.Models;

public class Subject
{
    [Key]
    [Required(ErrorMessage = "Please enter the subject code.")]
    [StringLength(20, ErrorMessage = "The subject code cannot exceed 20 characters.")]
    [RegularExpression(@"^[A-Za-z]{2,6}\d{3}$",
        ErrorMessage = "The subject code must be letters followed by 3 digits, like COMP001.")]
    public string Id { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter the subject name.")]
    [StringLength(100, ErrorMessage = "The subject name cannot exceed 100 characters.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter a category.")]
    [StringLength(100, ErrorMessage = "The category cannot exceed 100 characters.")]
    public string Category { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;
}