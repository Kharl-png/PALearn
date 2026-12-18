using System.Globalization;
using PALearn.Models;

namespace PALearn.Infrastructures;

public enum ScheduleFit
{
    Flexible,       // the request has no fixed schedule
    TutorNoHours,   // the tutor hasn't set any available hours
    Fits,           // every requested day is covered by one of the tutor's slots
    Outside         // at least one requested day/time is not covered
}

public record AvailabilityLine(string Day, string Times);

public static class AvailabilityHelper
{
    // Monday first, like the rest of the app
    public static readonly DayOfWeek[] WeekOrder =
    [
        DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday,
        DayOfWeek.Friday, DayOfWeek.Saturday, DayOfWeek.Sunday
    ];

    public static string FormatTime(TimeSpan t) =>
        DateTime.Today.Add(t).ToString("h:mm tt", CultureInfo.InvariantCulture);

    public static List<AvailabilityLine> ToLines(IEnumerable<TutorAvailability> slots)
    {
        var list = slots.ToList();
        return WeekOrder
            .Select(day => (Day: day, Slots: list.Where(s => s.Day == day).OrderBy(s => s.Start).ToList()))
            .Where(x => x.Slots.Count > 0)
            .Select(x => new AvailabilityLine(
                x.Day.ToString()[..3],
                string.Join(", ", x.Slots.Select(s => $"{FormatTime(s.Start)}–{FormatTime(s.End)}"))))
            .ToList();
    }

    public static ScheduleFit CheckFit(
        int requestDaysMask, TimeSpan? requestStart, TimeSpan? requestEnd,
        IReadOnlyCollection<TutorAvailability> slots)
    {
        if (requestDaysMask == 0 || requestStart is null || requestEnd is null)
            return ScheduleFit.Flexible;
        if (slots.Count == 0)
            return ScheduleFit.TutorNoHours;

        foreach (var day in ScheduleConflicts.GetDays(requestDaysMask))
        {
            var covered = slots.Any(s => s.Day == day
                                      && s.Start <= requestStart.Value
                                      && s.End >= requestEnd.Value);
            if (!covered) return ScheduleFit.Outside;
        }
        return ScheduleFit.Fits;
    }
}