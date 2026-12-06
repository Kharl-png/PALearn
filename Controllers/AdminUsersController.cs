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
    // LIST + SEARCH + ROLE/STATUS FILTERS
    public async Task<IActionResult> Index(string? search, string role = "all", string status = "all")
    {
        var banThreshold = DateTimeOffset.UtcNow.AddYears(50);

        var tutorIds = from ur in db.UserRoles
                       join r in db.Roles on ur.RoleId equals r.Id
                       where r.Name == Roles.Tutor
                       select ur.UserId;
        var adminIds = from ur in db.UserRoles
                       join r in db.Roles on ur.RoleId equals r.Id
                       where r.Name == Roles.Admin
                       select ur.UserId;

        var query = db.Users.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim();
            query = query.Where(u => u.UserName!.Contains(search) || u.Email!.Contains(search));
        }

        // Role filter ("student" = students who are not tutors, matching what the Role column shows)
        if (role == "tutor")
            query = query.Where(u => tutorIds.Contains(u.Id));
        else if (role == "student")
            query = query.Where(u => !tutorIds.Contains(u.Id) && !adminIds.Contains(u.Id));

        // Status filter
        if (status == "banned")
            query = query.Where(u => u.LockoutEnd != null && u.LockoutEnd > banThreshold);
        else if (status == "verified")
            query = query.Where(u => u.IsVerified && (u.LockoutEnd == null || u.LockoutEnd <= banThreshold));
        else if (status == "pending")
            query = query.Where(u => !u.IsVerified && (u.LockoutEnd == null || u.LockoutEnd <= banThreshold));

        var users = await query.OrderByDescending(u => u.TermsAcceptedAt).Take(200).ToListAsync();

        // One display role per user: Admin > Tutor > Student
        var ids = users.Select(u => u.Id).ToList();
        var roleRows = await (from ur in db.UserRoles
                              join r in db.Roles on ur.RoleId equals r.Id
                              where ids.Contains(ur.UserId)
                              select new { ur.UserId, RoleName = r.Name }).ToListAsync();

        ViewData["Roles"] = roleRows
            .GroupBy(x => x.UserId)
            .ToDictionary(
                g => g.Key,
                g => g.Any(x => x.RoleName == Roles.Admin) ? "Admin"
                   : g.Any(x => x.RoleName == Roles.Tutor) ? "Tutor"
                   : "Student");

        ViewData["Search"] = search;
        ViewData["Role"] = role;
        ViewData["Status"] = status;
        ViewData["BanThreshold"] = banThreshold;

        return View(users);
    }

    // BAN
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Ban(string id, string? search, string role = "all", string status = "all")
    {
        var user = await userManager.FindByIdAsync(id);
        if (user == null) return NotFound();

        if (user.Id == userManager.GetUserId(User))
        {
            TempData["Error"] = "You can't ban yourself.";
            return RedirectToAction(nameof(Index), new { search, role, status });
        }
        if (await userManager.IsInRoleAsync(user, Roles.Admin))
        {
            TempData["Error"] = "You can't ban another admin.";
            return RedirectToAction(nameof(Index), new { search, role, status });
        }

        await userManager.SetLockoutEnabledAsync(user, true);
        await userManager.SetLockoutEndDateAsync(user, DateTimeOffset.MaxValue);
        await userManager.UpdateSecurityStampAsync(user);

        TempData["Success"] = $"{user.UserName} was banned.";
        return RedirectToAction(nameof(Index), new { search, role, status });
    }

    // UNBAN
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Unban(string id, string? search, string role = "all", string status = "all")
    {
        var user = await userManager.FindByIdAsync(id);
        if (user == null) return NotFound();

        await userManager.SetLockoutEndDateAsync(user, null);
        await userManager.ResetAccessFailedCountAsync(user);

        TempData["Success"] = $"{user.UserName} was unbanned.";
        return RedirectToAction(nameof(Index), new { search, role, status });
    }
}