using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PALearn.Data;
using PALearn.Models;

namespace PALearn.ViewComponents;

public record NotificationBellModel(int Unread, List<Notification> Items);

public class NotificationBellViewComponent(ApplicationDbContext db, UserManager<ApplicationUser> users) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        var userId = users.GetUserId(UserClaimsPrincipal);
        var mine = db.Notifications.AsNoTracking().Where(x => x.UserId == userId);

        var unread = await mine.CountAsync(x => !x.IsRead);
        var items = await mine.OrderByDescending(x => x.CreatedAt).Take(15).ToListAsync();
        return View(new NotificationBellModel(unread, items));
    }
}
