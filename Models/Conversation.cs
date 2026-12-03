using System.ComponentModel.DataAnnotations;

namespace PALearn.Models;

public class Conversation
{
    public long Id { get; set; }

    [Required(ErrorMessage = "The student is required.")]
    public string StudentId { get; set; } = string.Empty;
    public ApplicationUser Student { get; set; } = null!;

    [Required(ErrorMessage = "The tutor is required.")]
    public string TutorId { get; set; } = string.Empty;
    public ApplicationUser Tutor { get; set; } = null!;

    public long? TransactionId { get; set; }
    public TutoringTransaction? Transaction { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime ExpiresAt { get; set; } = DateTime.UtcNow.AddDays(7);
    public DateTime? DeletedAt { get; set; }   // set when the cleanup job removes the messages

    public ICollection<Message> Messages { get; set; } = new List<Message>();
}