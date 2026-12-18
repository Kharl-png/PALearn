using System.ComponentModel.DataAnnotations;
using PALearn.Infrastructures;

namespace PALearn.Models.ViewModels;

public class ReviewItem
{
    public string StudentName { get; set; } = "";
    public string AvatarKey { get; set; } = "";
    public byte Rating { get; set; }
    public string? Comment { get; set; }
    public DateTime Date { get; set; }
    public List<string> Subjects { get; set; } = new();   // what the tutor taught in that session
}

public class ProfileViewModel
{
    public ApplicationUser User { get; set; } = null!;
    public bool IsOwner { get; set; }
    public bool IsTutor { get; set; }

    public int Completed { get; set; }
    public int Incomplete { get; set; }

    public double? AverageRating { get; set; }
    public int ReviewCount { get; set; }
    public List<ReviewItem> Reviews { get; set; } = new();

    public List<string> Specialties { get; set; } = new();
    public List<string> PreferredSubjects { get; set; } = new();

    public List<string> Skills { get; set; } = new();
    public List<AvailabilityLine> AvailabilityLines { get; set; } = new();
}

public class AvailabilitySlotInput
{
    public DayOfWeek Day { get; set; } = DayOfWeek.Monday;
    public TimeSpan? Start { get; set; }
    public TimeSpan? End { get; set; }
}

public class EditProfileViewModel
{
    [Required(ErrorMessage = "Full name is required"), MaxLength(100)]
    public string FullName { get; set; } = "";

    [Required(ErrorMessage = "Please pick an avatar")]
    public string AvatarKey { get; set; } = "";

    [Range(1, 6, ErrorMessage = "Year level must be between 1 and 6")]
    public byte? YearLevel { get; set; }

    [MaxLength(10, ErrorMessage = "Section is too long")]
    public string? Section { get; set; }

    [MaxLength(20)]
    public string? Gender { get; set; }

    [MaxLength(1000, ErrorMessage = "Introduction is too long (max 1000 characters)")]
    public string? Bio { get; set; }

    [Range(typeof(decimal), "1.0", "5.0", ErrorMessage = "GPA must be between 1.0 and 5.0")]
    public decimal? Gpa { get; set; }

    public List<string> PreferredSubjectIds { get; set; } = new();

    // ----- tutor-only (ignored by the controller for non-tutors) -----
    [MaxLength(200, ErrorMessage = "Link is too long")] public string? LinkedInUrl { get; set; }
    [MaxLength(200, ErrorMessage = "Link is too long")] public string? FacebookUrl { get; set; }
    [MaxLength(200, ErrorMessage = "Link is too long")] public string? GitHubUrl { get; set; }
    [MaxLength(200, ErrorMessage = "Link is too long")] public string? WebsiteUrl { get; set; }

    public List<string> Skills { get; set; } = new();
    public List<AvailabilitySlotInput> Availability { get; set; } = new();

    // filled by the controller, not posted
    public List<Subject> AllSubjects { get; set; } = new();
}