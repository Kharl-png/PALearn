using System.ComponentModel.DataAnnotations;

namespace PALearn.Models;

public class Message
{
    public long Id { get; set; }

    public long ConversationId { get; set; }
    public Conversation Conversation { get; set; } = null!;

    [Required(ErrorMessage = "The sender is required.")]
    public string SenderId { get; set; } = string.Empty;
    public ApplicationUser Sender { get; set; } = null!;

    [Required(ErrorMessage = "Please type a message.")]
    [StringLength(2000, ErrorMessage = "A message cannot exceed 2000 characters.")]
    public string Content { get; set; } = string.Empty;

    public DateTime SentAt { get; set; } = DateTime.UtcNow;
}