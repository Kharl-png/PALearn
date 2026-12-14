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
    public string Method { get; set; } = string.Empty;       // free text, e.g. "GCash"

    [StringLength(100)]
    public string? Reference { get; set; }

    [Required]
    public string RecordedById { get; set; } = string.Empty;
    public ApplicationUser RecordedBy { get; set; } = null!;

    public bool IsConfirmed { get; set; }                     // the tutor confirms receipt
    public DateTime? ConfirmedAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}