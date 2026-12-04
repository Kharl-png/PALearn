using System.ComponentModel.DataAnnotations;

namespace PALearn.Models;

public class VerificationRequest
{
    public long Id { get; set; }

    [Required(ErrorMessage = "The applicant is required.")]
    public string ApplicantId { get; set; } = string.Empty;
    public ApplicationUser Applicant { get; set; } = null!;

    [Required(ErrorMessage = "Please select the type of document.")]
    public VerificationType Type { get; set; }

    [Required(ErrorMessage = "Please upload a PDF file.")]
    [StringLength(260, ErrorMessage = "The file name is too long.")]
    public string FilePath { get; set; } = string.Empty;

    public VerificationStatus Status { get; set; } = VerificationStatus.Pending;

    [StringLength(500, ErrorMessage = "The reason cannot exceed 500 characters.")]
    public string? RejectionReason { get; set; }

    public string? ReviewedById { get; set; }
    public ApplicationUser? ReviewedBy { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ReviewedAt { get; set; }
}