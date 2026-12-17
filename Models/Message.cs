using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PALearn.Models;

public class Message
{
    public long Id { get; set; }

    public long ConversationId { get; set; }
    public Conversation Conversation { get; set; } = null!;

    [Required(ErrorMessage = "The sender is required.")]
    public string SenderId { get; set; } = string.Empty;
    public ApplicationUser Sender { get; set; } = null!;

    // Empty when the message is only a file
    [StringLength(2000, ErrorMessage = "A message cannot exceed 2000 characters.")]
    public string Content { get; set; } = string.Empty;

    [StringLength(260)]
    public string? AttachmentPath { get; set; }
    [StringLength(255)]
    public string? AttachmentName { get; set; }
    public long? AttachmentSize { get; set; }

    [NotMapped]
    public bool IsImage => Path.GetExtension(AttachmentPath)?.ToLowerInvariant()
        is ".jpg" or ".jpeg" or ".png" or ".webp";

    public DateTime SentAt { get; set; } = DateTime.UtcNow;
}