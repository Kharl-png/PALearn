namespace PALearn.Models;

// One weekly slot, e.g. Monday 6:00 PM - 9:00 PM. A tutor can have many per day.
public class TutorAvailability
{
    public int Id { get; set; }

    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;

    public DayOfWeek Day { get; set; }
    public TimeSpan Start { get; set; }
    public TimeSpan End { get; set; }
}