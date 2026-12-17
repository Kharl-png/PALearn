using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace PALearn.Models.ViewModels;

public class RequestFormViewModel : IValidatableObject
{
    public long? Id { get; set; }

    [Required(ErrorMessage = "Please choose a subject.")]
    public string? SubjectId { get; set; }

    [Required(ErrorMessage = "Please enter a title for your request.")]
    [StringLength(150, ErrorMessage = "The title cannot exceed 150 characters.")]
    public string Title { get; set; } = string.Empty;

    [StringLength(2000, ErrorMessage = "The description cannot exceed 2000 characters.")]
    public string? Description { get; set; }

    [Range(1, 1000, ErrorMessage = "Duration must be between 1 and 1000.")]
    public int DurationValue { get; set; } = 1;

    public DurationUnit DurationUnit { get; set; }
    public LocationType Location { get; set; }
    public Modality Modality { get; set; }

    [Range(0.01, 999999.99, ErrorMessage = "Budget must be greater than 0.")]
    public decimal Budget { get; set; }

    [Range(1, 5, ErrorMessage = "Struggle level must be between 1 and 5.")]
    public int StruggleLevel { get; set; } = 1;

    public List<DayOfWeek> ScheduleDays { get; set; } = [];
    public TimeSpan? ScheduleStart { get; set; }
    public TimeSpan? ScheduleEnd { get; set; }

    public List<SelectListItem> Subjects { get; set; } = [];

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (ScheduleDays.Any(day => !Enum.IsDefined(day)))
            yield return new ValidationResult("Choose valid days of the week.", [nameof(ScheduleDays)]);

        var hasTimes = ScheduleStart.HasValue || ScheduleEnd.HasValue;
        if (ScheduleDays.Count == 0)
        {
            if (hasTimes)
                yield return new ValidationResult(
                    "Choose at least one day for a fixed schedule.", [nameof(ScheduleDays)]);
            yield break;
        }

        if (!IsTimeOfDay(ScheduleStart) || !IsTimeOfDay(ScheduleEnd) || ScheduleStart >= ScheduleEnd)
            yield return new ValidationResult(
                "Choose a valid start and end time for the selected days.", [nameof(ScheduleStart)]);
    }

    private static bool IsTimeOfDay(TimeSpan? time) =>
        time.HasValue && time.Value >= TimeSpan.Zero && time.Value < TimeSpan.FromDays(1);
}