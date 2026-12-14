namespace PALearn.Infrastructures;

public static class DisplayFormat
{
    public static string TimeAgo(DateTime utc)
    {
        var span = DateTime.UtcNow - utc;
        if (span.TotalMinutes < 1) return "just now";
        if (span.TotalHours < 1) return $"{(int)span.TotalMinutes}m ago";
        if (span.TotalDays < 1) return $"{(int)span.TotalHours}h ago";
        return $"{(int)span.TotalDays}d ago";
    }

    public static string Difficulty(int level) => level switch
    {
        1 => "Beginner",
        2 => "Easy",
        3 => "Moderate",
        4 => "Hard",
        _ => "Very hard"
    };
}