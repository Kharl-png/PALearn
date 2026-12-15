using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PALearn.Data;
using PALearn.Infrastructures;
using PALearn.Models;

namespace PALearn.Services;

public class AdminUserService(
    ApplicationDbContext db,
    UserManager<ApplicationUser> userManager)
{
    public async Task<AdminUsersIndexViewModel> GetUsersAsync(string? search, string filter)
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

        var pendingIds = await db.VerificationRequests
            .Where(v => v.Status == VerificationStatus.Pending && ids.Contains(v.ApplicantId))
            .Select(v => v.ApplicantId)
            .Distinct()
            .ToListAsync();

        return new AdminUsersIndexViewModel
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
    }

    public async Task<AdminUserDetailsViewModel?> GetUserDetailsAsync(string id, string? search, string filter)
    {
        var user = await userManager.FindByIdAsync(id);
        if (user == null) return null;

        var roles = await userManager.GetRolesAsync(user);
        var isBanned = BanPolicy.IsPermanentlyBanned(user.LockoutEnd);
        var isTempLocked = !isBanned && user.LockoutEnd != null && user.LockoutEnd > DateTimeOffset.UtcNow;

        var docs = await db.VerificationRequests
            .Where(v => v.ApplicantId == id)
            .OrderByDescending(v => v.CreatedAt)
            .ToListAsync();

        var pending = docs.Any(d => d.Status == VerificationStatus.Pending);

        return new AdminUserDetailsViewModel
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
    }
}
