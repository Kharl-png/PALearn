using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PALearn.Data;
using PALearn.Models;

namespace PALearn.Services;

public class AdminModerationService(
    ApplicationDbContext db,
    NotificationService notifications,
    UserManager<ApplicationUser> userManager)
{
    private static DateTimeOffset BanThreshold => DateTimeOffset.UtcNow.AddYears(50);

    // ---------- ban ----------

    // Bans the user (if not already banned) and ends all of their ongoing sessions.
    public async Task<(ServiceResult Result, int Ended)> BanAsync(ApplicationUser target, string? reason, string adminId)
    {
        if (string.IsNullOrWhiteSpace(reason) || reason.Trim().Length > 500)
            return (ServiceResult.Fail("Please give a reason (max 500 characters)."), 0);
        if (target.Id == adminId)
            return (ServiceResult.Fail("You can't ban yourself."), 0);
        if (await userManager.IsInRoleAsync(target, Roles.Admin))
            return (ServiceResult.Fail("You can't ban an admin."), 0);

        var alreadyBanned = target.LockoutEnd != null && target.LockoutEnd > BanThreshold;
        if (!alreadyBanned)
        {
            await userManager.SetLockoutEnabledAsync(target, true);
            await userManager.SetLockoutEndDateAsync(target, DateTimeOffset.MaxValue);
            await userManager.UpdateSecurityStampAsync(target);

            db.UserBans.Add(new UserBan
            {
                UserId = target.Id,
                Reason = reason.Trim(),
                BannedById = adminId
            });
            await db.SaveChangesAsync();
        }

        return (ServiceResult.Ok(), await EndOngoingForUserAsync(target.Id));
    }

    // ---------- sessions ----------

    // Used when a user is banned. The other person is notified; the ban reason stays private.
    public async Task<int> EndOngoingForUserAsync(string userId)
    {
        var sessions = await db.TutoringTransactions
            .Include(t => t.Request)
            .Where(t => t.Status == TransactionStatus.Ongoing && (t.StudentId == userId || t.TutorId == userId))
            .ToListAsync();

        foreach (var t in sessions)
            Close(t, TransactionStatus.Incomplete, "Ended by admin (account review).");
        await db.SaveChangesAsync();

        foreach (var t in sessions)
        {
            var other = t.StudentId == userId ? t.TutorId : t.StudentId;
            await notifications.NotifyAsync(other, NotificationType.Completion,
                $"An admin ended \"{t.Request.Title}\". It is now Incomplete.", Link(t.Id));
        }
        return sessions.Count;
    }

    // Admin force-ends one session (used when both sides forgot to close it).
    public async Task<ServiceResult> ForceEndAsync(long id, CloseOutcome? outcome, string? reason)
    {
        var t = await db.TutoringTransactions.Include(x => x.Request).FirstOrDefaultAsync(x => x.Id == id);
        if (t == null) return ServiceResult.NotFound();

        if (t.Status != TransactionStatus.Ongoing) return ServiceResult.Fail("This session was already closed.");
        if (outcome == null) return ServiceResult.Fail("Please choose Completed or Incomplete.");

        reason = reason?.Trim();
        if (string.IsNullOrEmpty(reason)) return ServiceResult.Fail("Please enter a reason for ending the session.");
        if (reason.Length > 450) return ServiceResult.Fail("The reason cannot exceed 450 characters.");

        // same safeguards as the normal flow
        if (outcome == CloseOutcome.Completed)
        {
            if (t.StartedAt == null)
                return ServiceResult.Fail("This session never started, so it can only be ended as Incomplete.");
            if (t.TotalPaid < t.Fee)
                return ServiceResult.Fail($"The full fee isn't confirmed yet (₱{t.Fee - t.TotalPaid:0.##} remaining). End it as Incomplete instead.");
        }

        Close(t, outcome == CloseOutcome.Completed ? TransactionStatus.Completed : TransactionStatus.Incomplete,
            $"Ended by admin: {reason}");
        await db.SaveChangesAsync();

        var text = $"An admin ended \"{t.Request.Title}\". It is now {t.Status}.";
        await notifications.NotifyAsync(t.StudentId, NotificationType.Completion, text, Link(t.Id));
        await notifications.NotifyAsync(t.TutorId, NotificationType.Completion, text, Link(t.Id));
        return ServiceResult.Ok();
    }

    // ---------- helpers ----------

    private static void Close(TutoringTransaction t, TransactionStatus status, string reason)
    {
        t.Status = status;
        t.EndedAt = DateTime.UtcNow;
        t.EndReason = reason.Length > 500 ? reason[..500] : reason;
    }

    private static string Link(long id) => $"/Transactions/Details/{id}";
}