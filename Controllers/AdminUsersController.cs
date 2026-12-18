using Humanizer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PALearn.Infrastructures;
using PALearn.Models.ViewModels;
using PALearn.Data;
using PALearn.Models;

namespace PALearn.Controllers;

[Authorize(Roles = Roles.Admin)]
public class AdminUsersController(
    ApplicationDbContext db,
    UserManager<ApplicationUser> userManager) : Controller
{
    private static DateTimeOffset BanThreshold => DateTimeOffset.UtcNow.AddYears(50);

    // LIST + SEARCH + FILTER
    public async Task<IActionResult> Index(string? search, string filter = "all")
    {
        var query = db.Users.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(u => u.FullName.Contains(search) || u.UserName!.Contains(search) || u.Email!.Contains(search));

        var banThreshold = BanThreshold;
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

        ViewData["Roles"] = roleRows
            .GroupBy(x => x.UserId)
            .ToDictionary(g => g.Key, g => string.Join(", ", g.Select(x => x.RoleName)));
        ViewData["Pending"] = pendingIds.ToHashSet();
        ViewData["Search"] = search;
        ViewData["Filter"] = filter;
        ViewData["BanThreshold"] = banThreshold;

        return View(users);
    }

    // DETAILS
    public async Task<IActionResult> Details(string id, string? search, string filter = "all")
    {
        var user = await userManager.Users
            .Include(u => u.PreferredSubjects).ThenInclude(p => p.Subject)
            .Include(u => u.Skills)
            .Include(u => u.Availability)
            .FirstOrDefaultAsync(u => u.Id == id);
        if (user == null) return NotFound();

        var roles = await userManager.GetRolesAsync(user);
        var isBanned = user.LockoutEnd != null && user.LockoutEnd > BanThreshold;
        var isTempLocked = !isBanned && user.LockoutEnd != null && user.LockoutEnd > DateTimeOffset.UtcNow;

        var docs = await db.VerificationRequests
            .Where(v => v.ApplicantId == id)
            .OrderByDescending(v => v.CreatedAt)
            .ToListAsync();

        var pending = docs.Any(d => d.Status == VerificationStatus.Pending);

        // ----- same numbers as the user's own profile page -----
        var isTutor = roles.Contains(Roles.Tutor);
        var sessions = db.TutoringTransactions.Where(t => t.StudentId == id || t.TutorId == id);
        var completed = await sessions.CountAsync(t => t.Status == TransactionStatus.Completed);
        var incomplete = await sessions.CountAsync(t => t.Status == TransactionStatus.Incomplete);

        var reviews = await db.TutoringTransactions
            .Where(t => t.TutorId == id && t.TutorRating != null)
            .OrderByDescending(t => t.EndedAt)
            .Select(t => new ReviewItem
            {
                StudentName = t.Student.FullName != "" ? t.Student.FullName : t.Student.UserName!,
                AvatarKey = t.Student.AvatarKey,
                Rating = t.TutorRating!.Value,
                Comment = t.RatingComment,
                Date = t.EndedAt ?? t.CreatedAt,
                Subjects = t.Request.Subjects.Select(s => s.Subject.Name).ToList()
            })
            .ToListAsync();

        var subjectNames = user.PreferredSubjects.Select(p => p.Subject.Name).OrderBy(n => n).ToList();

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
            Filter = filter,
            Profile = new ProfileViewModel
            {
                User = user,
                IsOwner = false,
                IsTutor = isTutor,
                Completed = completed,
                Incomplete = incomplete,
                ReviewCount = reviews.Count,
                AverageRating = reviews.Count > 0 ? reviews.Average(r => (double)r.Rating) : null,
                Reviews = reviews.Take(10).ToList(),
                Specialties = isTutor ? subjectNames : new List<string>(),
                PreferredSubjects = isTutor ? new List<string>() : subjectNames,
                Skills = isTutor ? user.Skills.Select(s => s.Name).OrderBy(n => n).ToList() : new List<string>(),
                AvailabilityLines = isTutor ? AvailabilityHelper.ToLines(user.Availability) : new List<AvailabilityLine>()
            }
        };

        return View(vm);
    }

    // BAN (now takes a reason, submitted from the details page)
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Ban(string id, string reason, string? search, string filter = "all")
    {
        var user = await userManager.FindByIdAsync(id);
        if (user == null) return NotFound();

        if (string.IsNullOrWhiteSpace(reason) || reason.Length > 500)
        {
            TempData["Error"] = "Please give a reason (max 500 characters).";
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