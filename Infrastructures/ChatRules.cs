using System.Linq.Expressions;
using PALearn.Models;

namespace PALearn.Infrastructures;

public static class ChatRules
{
    // When this chat closes. null = open while the session is ongoing.
    // The conversation must be loaded WITH its Transaction.
    public static DateTime? ExpiresOn(Conversation c)
    {
        if (c.Transaction == null) return c.ExpiresAt;
        if (c.Transaction.Status == TransactionStatus.Ongoing) return null;
        return c.Transaction.EndedAt?.AddDays(7);
    }

    public static bool IsClosed(Conversation c, DateTime now) =>
        c.DeletedAt != null || (ExpiresOn(c) is { } e && e <= now);

    public static string Describe(Conversation c, DateTime now)
    {
        if (c.DeletedAt != null) return "Chat expired";
        var e = ExpiresOn(c);
        if (e == null) return "Open during your session";
        var days = (int)Math.Ceiling((e.Value - now).TotalDays);
        if (days <= 0) return "Chat expired";
        return days == 1 ? "History clears in 1 day" : $"History clears in {days} days";
    }

    // Same rules as above, written so the database can run them (used by the cleanup job)
    public static Expression<Func<Conversation, bool>> Expired(DateTime now)
    {
        var cutoff = now.AddDays(-7);
        return c => c.DeletedAt == null &&
            ((c.Transaction == null && c.ExpiresAt <= now) ||
             (c.Transaction != null
              && c.Transaction.Status != TransactionStatus.Ongoing
              && c.Transaction.EndedAt != null
              && c.Transaction.EndedAt <= cutoff));
    }
}