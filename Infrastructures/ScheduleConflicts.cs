using System.Globalization;
using PALearn.Models;

namespace PALearn.Infrastructures;

public static class ScheduleConflicts
{
    public const int AllDaysMask = (1 << 7) - 1;

    public static int ToMask(IEnumerable<DayOfWeek> days) =>
        days.Aggregate(0, (mask, day) => mask | (1 << (int)day));

    public static IReadOnlyList<DayOfWeek> GetDays(int daysMask) =>
        Enum.GetValues<DayOfWeek>()
            .Where(day => (daysMask & (1 << (int)day)) != 0)
            .ToList();

    public static bool HasConflict(
        int firstDaysMask, TimeSpan? firstStart, TimeSpan? firstEnd,
        int secondDaysMask, TimeSpan? secondStart, TimeSpan? secondEnd)
    {
        return (firstDaysMask & secondDaysMask) != 0
            && firstStart.HasValue && firstEnd.HasValue
            && secondStart.HasValue && secondEnd.HasValue
            && firstStart.Value < secondEnd.Value
            && secondStart.Value < firstEnd.Value;
    }

    public static string Format(int daysMask, TimeSpan? start, TimeSpan? end)
    {
        var days = GetDays(daysMask)
            .OrderBy(day => ((int)day + 6) % 7)
            .Select(day => day.ToString()[..3]);
        var dayText = string.Join(", ", days);
        if (start is null || end is null)
            return dayText;

        return $"{dayText} · {DateTime.Today.Add(start.Value).ToString("h:mm tt", CultureInfo.InvariantCulture)}–{DateTime.Today.Add(end.Value).ToString("h:mm tt", CultureInfo.InvariantCulture)}";
    }
}
