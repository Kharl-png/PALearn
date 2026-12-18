using System.ComponentModel.DataAnnotations;

namespace PALearn.Models;

public class SupportTicket
{
    public long Id { get; set; }

    [Required(ErrorMessage = "The customer is required.")]
    public string CustomerId { get; set; } = string.Empty;
    public ApplicationUser Customer { get; set; } = null!;

    [Required(ErrorMessage = "Please enter a title.")]
    [StringLength(150, ErrorMessage = "The title cannot exceed 150 characters.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please describe your concern.")]
    [StringLength(3000, MinimumLength = 10,
        ErrorMessage = "Your message must be between 10 and 3000 characters.")]
    public string Description { get; set; } = string.Empty;

    public long? TransactionId { get; set; }          // the transaction the complaint is about, if any
    public TutoringTransaction? Transaction { get; set; }

    public string? ReportedUserId { get; set; }       // the user being complained about, if any
    public ApplicationUser? ReportedUser { get; set; }

    public TicketStatus Status { get; set; } = TicketStatus.Open;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ResolvedAt { get; set; }

    public ICollection<TicketAttachment> Attachments { get; set; } = new List<TicketAttachment>();

    [StringLength(500)]
    public string? AdminNote { get; set; }   // the admin's decision note, shown to the people involved
}

public class TicketAttachment
{
    public long Id { get; set; }

    public long TicketId { get; set; }
    public SupportTicket Ticket { get; set; } = null!;

    [Required(ErrorMessage = "Please attach images about your concern.")]
    [StringLength(260, ErrorMessage = "The file name is too long.")]
    public string FilePath { get; set; } = string.Empty;
}