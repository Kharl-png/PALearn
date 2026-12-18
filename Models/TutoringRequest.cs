using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace PALearn.Models;

public class TutoringRequest
{
    public long Id { get; set; }

    [Required(ErrorMessage = "The author is required.")]
    public string AuthorId { get; set; } = string.Empty;
    public ApplicationUser Author { get; set; } = null!;

    [Required(ErrorMessage = "Please enter a title for your request.")]
    [StringLength(150, ErrorMessage = "The title cannot exceed 150 characters.")]
    public string Title { get; set; } = string.Empty;

    [StringLength(2000, ErrorMessage = "The description cannot exceed 2000 characters.")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Please enter how long you need help.")]
    [Range(1, 1000, ErrorMessage = "Duration must be between 1 and 1000.")]
    public int DurationValue { get; set; }

    [Required(ErrorMessage = "Please select a duration unit (hours, days, or weeks).")]
    public DurationUnit DurationUnit { get; set; }

    [Required(ErrorMessage = "Please select a location (within or outside PUP).")]
    public LocationType Location { get; set; }

    [Required(ErrorMessage = "Please select a modality (online or physical).")]
    public Modality Modality { get; set; }

    [Required(ErrorMessage = "Please enter your budget.")]
    [Range(0.01, 999999.99, ErrorMessage = "Budget must be greater than 0.")]
    [Precision(8, 2)]
    public decimal Budget { get; set; }

    [Required(ErrorMessage = "Please rate your struggle level.")]
    [Range(1, 5, ErrorMessage = "Struggle level must be between 1 and 5.")]
    public int StruggleLevel { get; set; }

    [Range(0, 127)]
    public int ScheduleDaysMask { get; set; }
    public TimeSpan? ScheduleStart { get; set; }
    public TimeSpan? ScheduleEnd { get; set; }

    public RequestStatus Status { get; set; } = RequestStatus.Open;
    public bool IsArchived { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<RequestSubject> Subjects { get; set; } = new List<RequestSubject>();
    public ICollection<TutorApplication> Applications { get; set; } = new List<TutorApplication>();
}

public class RequestSubject
{
    public long RequestId { get; set; }
    public TutoringRequest Request { get; set; } = null!;

    public string SubjectId { get; set; } = string.Empty;
    public Subject Subject { get; set; } = null!;
}   