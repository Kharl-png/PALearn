using System.ComponentModel.DataAnnotations;

namespace PALearn.Models;

public enum NotificationType { RequestApplication, Message, Payment, Completion, Verification, ApplicationResult }

public class Notification
{
    public long Id { get; set; }
    public string UserId { get; set; } = string.Empty;   // recipient
    public ApplicationUser User { get; set; } = null!;
    public NotificationType Type { get; set; }
    [MaxLength(200)] public string Text { get; set; } = string.Empty;
    [MaxLength(300)] public string Url { get; set; } = string.Empty;   // local path, built by the server
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
