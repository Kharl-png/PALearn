using Humanizer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PALearn.Data;
using PALearn.Infrastructures;
using PALearn.Models;
using PALearn.Services;

namespace PALearn.Controllers;

[Authorize(Roles = Roles.Admin)]
public class AdminUsersController(
    ApplicationDbContext db,
    UserManager<ApplicationUser> userManager,
    AdminUserService adminUserService) : Controller
{
    // LIST + SEARCH + FILTER
    public async Task<IActionResult> Index(string? search, string filter = "all")
    {
        var vm = await adminUserService.GetUsersAsync(search, filter);
        return View(vm);
    }

    // DETAILS
    public async Task<IActionResult> Details(string id, string? search, string filter = "all")
    {
        var vm = await adminUserService.GetUserDetailsAsync(id, search, filter);
        if (vm == null) return NotFound();

        return View(vm);
    }

    // BAN (now takes a reason, submitted from the details page)
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Ban(string id, string reason, string? search, string filter = "all")
    {
        var user = await userManager.FindByIdAsync(id);
        if (user == null) return NotFound();

        if (string.IsNullOrWhiteSpace(reason) || reason.Length > BanPolicy.MaxReasonLength)
        {
            TempData["Error"] = $"Please give a reason (max {BanPolicy.MaxReasonLength} characters).";
            return RedirectToAction(nameof(Details), new { id, search, filter });
        }
        if (user.Id == userManager.GetUserId(User))
        {
            TempData["Error"] = "You can't ban yourself.";
            return RedirectToAction(nameof(Details), new { id, search, filter });
        }
        if (await userManager.IsInRoleAsync(user, Roles.Admin))
        {
            TempData["Error"] = "You can't ban another admin.";
            return RedirectToAction(nameof(Details), new { id, search, filter });
        }

        await userManager.SetLockoutEnabledAsync(user, true);
        await userManager.SetLockoutEndDateAsync(user, DateTimeOffset.MaxValue);
        await userManager.UpdateSecurityStampAsync(user);

        db.UserBans.Add(new UserBan
        {
            UserId = user.Id,
            Reason = reason.Trim(),
            BannedById = userManager.GetUserId(User)
        });
        await db.SaveChangesAsync();

        TempData["Success"] = $"{user.UserName} was banned.";
        return RedirectToAction(nameof(Details), new { id, search, filter });
    }

    // UNBAN
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Unban(string id, string? search, string filter = "all")
    {
        var user = await userManager.FindByIdAsync(id);
        if (user == null) return NotFound();

        await userManager.SetLockoutEndDateAsync(user, null);
        await userManager.ResetAccessFailedCountAsync(user);

        var activeBans = await db.UserBans.Where(b => b.UserId == id && b.LiftedAt == null).ToListAsync();
        foreach (var b in activeBans) b.LiftedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();

        TempData["Success"] = $"{user.UserName} was unbanned.";
        return RedirectToAction(nameof(Details), new { id, search, filter });
    }
}