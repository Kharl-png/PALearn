using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PALearn.Data;
using PALearn.Models;

namespace PALearn.Controllers;

[Authorize(Roles = Roles.Admin)]
public class AdminUsersController(
    ApplicationDbContext db,
    UserManager<ApplicationUser> userManager) : Controller
{
    // LIST + SEARCH + FILTER
    public async Task<IActionResult> Index(string? search, string filter = "all")
    {
        var query = db.Users.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(u => u.UserName!.Contains(search) || u.Email!.Contains(search));
        }

        var banThreshold = DateTimeOffset.UtcNow.AddYears(50);
        if (filter == "banned")
            query = query.Where(u => u.LockoutEnd != null && u.LockoutEnd > banThreshold);
        else if (filter == "active")
            query = query.Where(u => u.LockoutEnd == null || u.LockoutEnd <= banThreshold);

        var users = await query.OrderBy(u => u.Email).Take(200).ToListAsync();

        // Load each user's role(s) in one query
        var ids = users.Select(u => u.Id).ToList();
        var roleRows = await (from ur in db.UserRoles
                              join r in db.Roles on ur.RoleId equals r.Id
                              where ids.Contains(ur.UserId)
                              select new { ur.UserId, RoleName = r.Name }).ToListAsync();

        ViewData["Roles"] = roleRows
            .GroupBy(x => x.UserId)
            .ToDictionary(g => g.Key, g => string.Join(", ", g.Select(x => x.RoleName)));
        ViewData["Search"] = search;
        ViewData["Filter"] = filter;
        ViewData["BanThreshold"] = banThreshold;

        return View(users);
    }

    // BAN
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Ban(string id, string? search, string filter = "all")
    {
        var user = await userManager.FindByIdAsync(id);
        if (user == null) return NotFound();

        if (user.Id == userManager.GetUserId(User))
        {
            TempData["Error"] = "You can't ban yourself.";
            return RedirectToAction(nameof(Index), new { search, filter });
        }
        if (await userManager.IsInRoleAsync(user, Roles.Admin))
        {
            TempData["Error"] = "You can't ban another admin.";
            return RedirectToAction(nameof(Index), new { search, filter });
        }

        await userManager.SetLockoutEnabledAsync(user, true);
        await userManager.SetLockoutEndDateAsync(user, DateTimeOffset.MaxValue);
        await userManager.UpdateSecurityStampAsync(user); // invalidates their current login

        TempData["Success"] = $"{user.UserName} was banned.";
        return RedirectToAction(nameof(Index), new { search, filter });
    }

    // UNBAN
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Unban(string id, string? search, string filter = "all")
    {
        var user = await userManager.FindByIdAsync(id);
        if (user == null) return NotFound();

        await userManager.SetLockoutEndDateAsync(user, null);
        await userManager.ResetAccessFailedCountAsync(user);

        TempData["Success"] = $"{user.UserName} was unbanned.";
        return RedirectToAction(nameof(Index), new { search, filter });
    }
}