using NUnit.Framework;
using PALearn.Infrastructures;

namespace PALearn.Tests;

[TestFixture]
public class ScheduleConflictsTests
{
    // Tests: two schedules on the same day whose times overlap (9-11 and 10-12).
    // Expected: a conflict is detected, so the result is true.
    [Test]
    public void HasConflict_OverlappingTimesSameDay_ReturnsTrue()
    {
        var result = ScheduleConflicts.HasConflict(
            1, TimeSpan.FromHours(9), TimeSpan.FromHours(11),
            1, TimeSpan.FromHours(10), TimeSpan.FromHours(12));

        Assert.That(result, Is.True);
    }

    // Tests: two schedules on the same day where one ends exactly when the other starts (9-11 and 11-12).
    // Expected: no conflict, because touching intervals don't overlap, so the result is false.
    [Test]
    public void HasConflict_TouchingIntervals_ReturnsFalse()
    {
        var result = ScheduleConflicts.HasConflict(
            1, TimeSpan.FromHours(9), TimeSpan.FromHours(11),
            1, TimeSpan.FromHours(11), TimeSpan.FromHours(12));

        Assert.That(result, Is.False);
    }

    // Tests: overlapping times on different days (mask 2 = Monday, mask 4 = Tuesday).
    // Expected: no conflict, because the days share no bits, so the result is false.
    [Test]
    public void HasConflict_DifferentDays_ReturnsFalse()
    {
        var result = ScheduleConflicts.HasConflict(
            2, TimeSpan.FromHours(9), TimeSpan.FromHours(11),
            4, TimeSpan.FromHours(10), TimeSpan.FromHours(12));

        Assert.That(result, Is.False);
    }

    // Tests: one schedule has no start or end time (null) on a shared day.
    // Expected: no conflict can be determined, so the result is false.
    [Test]
    public void HasConflict_MissingTime_ReturnsFalse()
    {
        var result = ScheduleConflicts.HasConflict(
            1, null, null,
            1, TimeSpan.FromHours(10), TimeSpan.FromHours(12));

        Assert.That(result, Is.False);
    }
}