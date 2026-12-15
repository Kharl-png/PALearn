using Humanizer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PALearn.Data;
using PALearn.Infrastructures;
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
            query = query.Where(u => u.UserName!.Contains(search) || u.Email!.Contains(search));

        var banThreshold = BanPolicy.PermanentBanThreshold;
        if (filter == "banned")
            query = query.Where(u => u.LockoutEnd != null && u.LockoutEnd > banThreshold);
        else if (filter == "active")
            query = query.Where(u => u.LockoutEnd == null || u.LockoutEnd <= banThreshold);

        var users = await query.OrderBy(u => u.Email).Take(200).ToListAsync();
        var ids = users.Select(u => u.Id).ToList();

        var roleRows = await (from ur in db.UserRoles
                              join r in db.Roles on ur.RoleId equals r.Id
                              where ids.Contains(ur.UserId)
                              select new { ur.UserId, RoleName = r.Name }).ToListAsync();

        // Users with at least one pending verification request
        var pendingIds = await db.VerificationRequests
            .Where(v => v.Status == VerificationStatus.Pending && ids.Contains(v.ApplicantId))
            .Select(v => v.ApplicantId)
            .Distinct()
            .ToListAsync();

        var vm = new AdminUsersIndexViewModel
        {
            Users = users,
            Roles = roleRows
                .GroupBy(x => x.UserId)
                .ToDictionary(g => g.Key, g => string.Join(", ", g.Select(x => x.RoleName))),
            Pending = pendingIds.ToHashSet(),
            Search = search,
            Filter = filter,
            BanThreshold = banThreshold
        };

        return View(vm);
    }

    // DETAILS
    public async Task<IActionResult> Details(string id, string? search, string filter = "all")
    {
        var user = await userManager.FindByIdAsync(id);
        if (user == null) return NotFound();

        var roles = await userManager.GetRolesAsync(user);
        var isBanned = BanPolicy.IsPermanentlyBanned(user.LockoutEnd);
        var isTempLocked = !isBanned && user.LockoutEnd != null && user.LockoutEnd > DateTimeOffset.UtcNow;

        var docs = await db.VerificationRequests
            .Where(v => v.ApplicantId == id)
            .OrderByDescending(v => v.CreatedAt)
            .ToListAsync();

        var pending = docs.Any(d => d.Status == VerificationStatus.Pending);

        var vm = new AdminUserDetailsViewModel
        {
            User = user,
            Role = roles.Count > 0 ? string.Join(", ", roles) : "-",
            IsBanned = isBanned,
            IsTempLocked = isTempLocked,
            VerificationStatus = user.IsVerified ? "Verified" : pending ? "Pending" : "Unverified",
            ActiveBan = isBanned
                ? await db.UserBans.Where(b => b.UserId == id && b.LiftedAt == null)
                                   .OrderByDescending(b => b.BannedAt).FirstOrDefaultAsync()
                : null,
            Documents = docs,
            Search = search,
            Filter = filter
        };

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