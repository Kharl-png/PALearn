namespace PALearn.Infrastructures;

public static class BanPolicy
{
    public const int MaxReasonLength = 500;

    public static DateTimeOffset PermanentBanThreshold => DateTimeOffset.UtcNow.AddYears(50);

    public static bool IsPermanentlyBanned(DateTimeOffset? lockoutEnd, DateTimeOffset? threshold = null) =>
        lockoutEnd.HasValue && lockoutEnd.Value > (threshold ?? PermanentBanThreshold);
}
