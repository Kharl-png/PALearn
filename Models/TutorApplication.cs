using System.ComponentModel.DataAnnotations;

namespace PALearn.Models;

public class TutorApplication
{
    public long Id { get; set; }

    public long RequestId { get; set; }
    public TutoringRequest Request { get; set; } = null!;

    [Required(ErrorMessage = "The applicant is required.")]
    public string ApplicantId { get; set; } = string.Empty;
    public ApplicationUser Applicant { get; set; } = null!;

    [Required(ErrorMessage = "Please include a short message about your standing.")]
    [StringLength(1000, MinimumLength = 10,
        ErrorMessage = "Your message must be between 10 and 1000 characters.")]
    public string Message { get; set; } = string.Empty;

    public ApplicationStatus Status { get; set; } = ApplicationStatus.Pending;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}