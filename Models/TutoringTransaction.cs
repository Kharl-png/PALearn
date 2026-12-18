using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace PALearn.Models;

public class TutoringTransaction
{
    public long Id { get; set; }

    public long RequestId { get; set; }
    public TutoringRequest Request { get; set; } = null!;

    [Required(ErrorMessage = "The student is required.")]
    public string StudentId { get; set; } = string.Empty;
    public ApplicationUser Student { get; set; } = null!;

    [Required(ErrorMessage = "The tutor is required.")]
    public string TutorId { get; set; } = string.Empty;
    public ApplicationUser Tutor { get; set; } = null!;

    [Required(ErrorMessage = "Please enter the fee.")]
    [Range(0.01, 999999.99, ErrorMessage = "Fee must be greater than 0.")]
    [Precision(8, 2)]
    public decimal Fee { get; set; }

    [Required(ErrorMessage = "Please enter the down payment.")]
    [Range(0, 999999.99, ErrorMessage = "Down payment cannot be negative.")]
    [Precision(8, 2)]
    public decimal DownPayment { get; set; }

    [Range(0, 999999.99, ErrorMessage = "Total paid cannot be negative.")]
    [Precision(8, 2)]
    public decimal TotalPaid { get; set; }

    public TransactionStatus Status { get; set; } = TransactionStatus.Ongoing;

    public DateTime AcceptedAt { get; set; } = DateTime.UtcNow;
    public DateTime? StartedAt { get; set; }
    public DateTime? EndedAt { get; set; }

    [StringLength(500, ErrorMessage = "The reason cannot exceed 500 characters.")]
    public string? EndReason { get; set; }   // required in your logic when Status is Incomplete

    [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5.")]
    public byte? TutorRating { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Closing: each person's own answer
    public CloseOutcome? StudentOutcome { get; set; }
    public CloseOutcome? TutorOutcome { get; set; }

    [StringLength(500)] public string? StudentReason { get; set; }
    [StringLength(500)] public string? TutorReason { get; set; }

    [StringLength(500)] public string? RatingComment { get; set; }

    public ICollection<TransactionPayment> Payments { get; set; } = new List<TransactionPayment>();
}