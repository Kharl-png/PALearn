using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PALearn.Data;
using PALearn.Models;
using PALearn.Infrastructures;

namespace PALearn.Controllers;

[Authorize(Roles = Roles.Admin)]
public class AdminTicketsController(
    ApplicationDbContext db,
    UserManager<ApplicationUser> userManager,
    IWebHostEnvironment env) : Controller
{
    // COMPLAINTS INBOX: "open" (default) or "all"
    public async Task<IActionResult> Index(string filter = "open")
    {
        var query = db.SupportTickets
            .Include(t => t.Customer)
            .Include(t => t.ReportedUser)
            .Include(t => t.Transaction)
            .Include(t => t.Attachments)
            .AsQueryable();

        if (filter != "all")
            query = query.Where(t => t.Status == TicketStatus.Open || t.Status == TicketStatus.InProgress);

        var tickets = await query.OrderByDescending(t => t.CreatedAt).ToListAsync();

        ViewData["Filter"] = filter == "all" ? "all" : "open";
        return View(tickets);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Resolve(long id, string? note, string filter = "open")
    {
        var (ticket, error) = await PrepareAsync(id, note);
        if (error != null) return Back(filter, error, true);
        if (ticket!.ReportedUserId != null || ticket.TransactionId != null)
            return Back(filter, "Only general support requests can be resolved this way.", true);

        ticket.Status = TicketStatus.Resolved;
        ticket.AdminNote = note!.Trim();
        ticket.ResolvedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return Back(filter, "Support request resolved. Your response is visible to the customer.");
    }

    // START REVIEW: Open -> InProgress
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Review(long id, string filter = "open")
    {
        var ticket = await db.SupportTickets.FindAsync(id);
        if (ticket == null) return NotFound();
        if (ticket.Status != TicketStatus.Open)
            return Back(filter, "This report is already in review or decided.", true);

        ticket.Status = TicketStatus.InProgress;
        await db.SaveChangesAsync();
        return Back(filter, "Marked as in review.");
    }

    // VIEW AN ATTACHMENT (admins can open any)
    public async Task<IActionResult> Attachment(long id)
    {
        var a = await db.TicketAttachments.FindAsync(id);
        if (a == null) return NotFound();
        return PrivateFiles.Serve(this, env, a.FilePath);
    }

    // DISMISS: the note goes to both people
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Dismiss(long id, string? note, string filter = "open")
    {
        var (ticket, error) = await PrepareAsync(id, note);
        if (error != null) return Back(filter, error, true);

        ticket!.Status = TicketStatus.Closed;
        ticket.AdminNote = note!.Trim();
        ticket.ResolvedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();

        return Back(filter, "Report dismissed. Both people can see your note.");
    }

    // BAN the reported user: the note becomes the ban reason
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Ban(long id, string? note, string filter = "open")
    {
        var (ticket, error) = await PrepareAsync(id, note);
        if (error != null) return Back(filter, error, true);

        var target = ticket!.ReportedUser;
        if (target == null)
            return Back(filter, "This report has no reported user to ban.", true);
        if (target.Id == userManager.GetUserId(User))
            return Back(filter, "You can't ban yourself.", true);
        if (await userManager.IsInRoleAsync(target, Roles.Admin))
            return Back(filter, "You can't ban an admin.", true);

        var text = note!.Trim();
        var alreadyBanned = target.LockoutEnd != null
            && target.LockoutEnd > DateTimeOffset.UtcNow.AddYears(50);

        if (!alreadyBanned)
        {
            await userManager.SetLockoutEnabledAsync(target, true);
            await userManager.SetLockoutEndDateAsync(target, DateTimeOffset.MaxValue);
            await userManager.UpdateSecurityStampAsync(target);

            db.UserBans.Add(new UserBan
            {
                UserId = target.Id,
                Reason = text,
                BannedAt = DateTime.UtcNow,
                BannedById = userManager.GetUserId(User)
            });
        }

        ticket.Status = TicketStatus.Resolved;
        ticket.AdminNote = text;
        ticket.ResolvedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();

        return Back(filter, alreadyBanned
            ? "That user was already banned. The report was marked as action taken."
            : $"{target.UserName} was banned.");
    }

    // ---------- helpers ----------

    private async Task<(SupportTicket? Ticket, string? Error)> PrepareAsync(long id, string? note)
    {
        var ticket = await db.SupportTickets
            .Include(t => t.ReportedUser)
            .FirstOrDefaultAsync(t => t.Id == id);
        if (ticket == null) return (null, "Report not found.");

        if (ticket.Status is TicketStatus.Resolved or TicketStatus.Closed)
            return (null, "This report was already decided.");

        note = note?.Trim();
        if (string.IsNullOrEmpty(note)) return (null, "Please write a decision note.");
        if (note.Length > 500) return (null, "The note cannot exceed 500 characters.");

        return (ticket, null);
    }

    private IActionResult Back(string filter, string message, bool error = false)
    {
        TempData[error ? "Error" : "Success"] = message;
        return RedirectToAction(nameof(Index), new { filter });
    }
}