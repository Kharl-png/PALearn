using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PALearn.Infrastructures;
using System.ComponentModel.DataAnnotations;

namespace PALearn.Models;

public class ApplicationUser : IdentityUser
{

    [Required(ErrorMessage = "Course is required"), MaxLength(100)]
    public string Course { get; set; } = string.Empty;

    [Required(ErrorMessage = "Full name is required"), MaxLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Range(1, 6, ErrorMessage = "Year level must be between 1 and 6")]
    public byte? YearLevel { get; set; }

    [MaxLength(10, ErrorMessage = "Section name is too long")]
    public string? Section { get; set; }

    [MaxLength(20, ErrorMessage = "Gender is too long")]
    public string? Gender { get; set; }                  // includes "Prefer not to say"

    [Range(1.0, 5.0, ErrorMessage = "GPA must be between 1.0 and 5.0")]
    [Precision(3, 2)]
    public decimal? Gpa { get; set; }                    // optional, 1.0-5.0

    [MaxLength(1000, ErrorMessage = "Bio is too long (max 1000 characters)")]
    public string? Bio { get; set; } = "Empty bio";
    [MaxLength(32)]
    public string AvatarKey { get; set; } = Avatars.Default;

    // Tutor links (stored already normalized: https://...)
    [MaxLength(200)] public string? LinkedInUrl { get; set; }
    [MaxLength(200)] public string? FacebookUrl { get; set; }
    [MaxLength(200)] public string? GitHubUrl { get; set; }
    [MaxLength(200)] public string? WebsiteUrl { get; set; }

    public bool IsVerified { get; set; }                 // admin approves COR / ID
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? TermsAcceptedAt { get; set; }       // proof of the agreement checkbox

    public ICollection<UserSubject> PreferredSubjects { get; set; } = new List<UserSubject>();
    public ICollection<UserSkill> Skills { get; set; } = new List<UserSkill>();
    public ICollection<TutorAvailability> Availability { get; set; } = new List<TutorAvailability>();
}