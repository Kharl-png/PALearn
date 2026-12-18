using System.ComponentModel.DataAnnotations;

namespace PALearn.Models;

public class SessionMaterial
{
    public long Id { get; set; }

    public long TransactionId { get; set; }
    public TutoringTransaction Transaction { get; set; } = null!;

    [Required, StringLength(100)]
    public string Title { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    [Required, StringLength(200)]
    public string FileName { get; set; } = string.Empty;

    [Required, StringLength(260)]
    public string FilePath { get; set; } = string.Empty;     // relative to PrivateUploads

    public long FileSize { get; set; }

    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
}