using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace PALearn.Models;

public class TransactionPayment
{
    public long Id { get; set; }

    public long TransactionId { get; set; }
    public TutoringTransaction Transaction { get; set; } = null!;

    public PaymentType Type { get; set; }

    [Precision(8, 2)]
    public decimal Amount { get; set; }

    [Required, StringLength(50)]
    public string Method { get; set; } = string.Empty;       // e.g. "GCash"

    [StringLength(100)]
    public string? Reference { get; set; }                   // optional only for cash

    [StringLength(260)]
    public string? ProofPath { get; set; }                   // relative to PrivateUploads

    [Required]
    public string RecordedById { get; set; } = string.Empty;
    public ApplicationUser RecordedBy { get; set; } = null!;

    public bool IsConfirmed { get; set; }                     // the tutor verified it
    public DateTime? ConfirmedAt { get; set; }

    public DateTime? RejectedAt { get; set; }
    [StringLength(300)]
    public string? RejectionReason { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // ---- computed, not saved to the database ----
    public bool IsRejected => RejectedAt != null;

    public bool AwaitingVerification => !IsConfirmed && !IsRejected && ProofPath != null;

    // The student still has to send (or resend) proof for this row
    public bool NeedsProof => !IsConfirmed && Amount > 0 &&
        (Type == PaymentType.Upfront
            ? ProofPath == null || IsRejected
            : ProofPath == null && !IsRejected);

    // A rejected balance payment is history only; the student records a new one
    public bool CountsTowardFee => !(Type == PaymentType.Balance && IsRejected);
}