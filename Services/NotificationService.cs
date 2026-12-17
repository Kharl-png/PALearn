using Microsoft.EntityFrameworkCore;
using PALearn.Data;
using PALearn.Models;

namespace PALearn.Services;

public class NotificationService(ApplicationDbContext db)
{
    // Call AFTER your own SaveChangesAsync succeeds. This saves by itself.
    public async Task NotifyAsync(string userId, NotificationType type, string text, string url)
    {
        if (text.Length > 200) text = text[..197] + "...";

        // One unread entry per chat: bump it instead of adding another
        var n = type == NotificationType.Message
            ? await db.Notifications.FirstOrDefaultAsync(x =>
                x.UserId == userId && x.Type == type && x.Url == url && !x.IsRead)
            : null;

        if (n == null)
        {
            n = new Notification { UserId = userId, Type = type, Url = url };
            db.Notifications.Add(n);
        }
        n.Text = text;
        n.CreatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
    }
}
