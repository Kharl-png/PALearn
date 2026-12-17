using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PALearn.Data;
using PALearn.Models;
using PALearn.Services;

namespace PALearn.Controllers;

[Authorize(Roles = Roles.Admin)]
public class AdminSessionsController(
    ApplicationDbContext db,
    NotificationService notifications) : Controller
{
    // Oldest first, so the most likely forgotten sessions are on top
    public async Task<IActionResult> Index()
    {
        var sessions = await db.TutoringTransactions
            .AsNoTracking()
            .Include(t => t.Request)
            .Include(t => t.Student)
            .Include(t => t.Tutor)
            .Where(t => t.Status == TransactionStatus.Ongoing)
            .OrderBy(t => t.StartedAt ?? t.AcceptedAt)
            .ToListAsync();

        return View(sessions);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> End(long id, CloseOutcome? outcome, string? reason)
    {
        var t = await db.TutoringTransactions
            .Include(x => x.Request)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (t == null) return NotFound();

        if (t.Status != TransactionStatus.Ongoing)
            return Back("This session was already closed.", true);
        if (outcome == null)
            return Back("Please choose Completed or Incomplete.", true);

        reason = reason?.Trim();
        if (string.IsNullOrEmpty(reason))
            return Back("Please enter a reason for ending the session.", true);
        if (reason.Length > 450)
            return Back("The reason cannot exceed 450 characters.", true);

        // Same safeguards as the normal flow: Completed needs a started session and the full fee confirmed
        if (outcome == CloseOutcome.Completed)
        {
            if (t.StartedAt == null)
                return Back("This session never started, so it can only be ended as Incomplete.", true);
            if (t.TotalPaid < t.Fee)
                return Back($"The full fee isn't confirmed yet (₱{t.Fee - t.TotalPaid:0.##} remaining). End it as Incomplete instead.", true);
        }

        t.Status = outcome == CloseOutcome.Completed
            ? TransactionStatus.Completed
            : TransactionStatus.Incomplete;
        t.EndedAt = DateTime.UtcNow;
        t.EndReason = $"Ended by admin: {reason}";

        await db.SaveChangesAsync();

        var url = Url.Action("Details", "Transactions", new { id })!;
        var text = $"An admin ended \"{t.Request.Title}\". It is now {t.Status}.";
        await notifications.NotifyAsync(t.StudentId, NotificationType.Completion, text, url);
        await notifications.NotifyAsync(t.TutorId, NotificationType.Completion, text, url);

        return Back($"Session ended as {t.Status}. Both users were notified.");
    }

    private IActionResult Back(string message, bool error = false)
    {
        TempData[error ? "Error" : "Success"] = message;
        return RedirectToAction(nameof(Index));
    }
}