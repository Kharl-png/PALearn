using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PALearn.Data;
using PALearn.Infrastructures;
using PALearn.Models;
using PALearn.Models.ViewModels;
using PALearn.Services;

namespace PALearn.Controllers;

[Authorize(Roles = Roles.Admin)]
public class AdminSessionsController(
    ApplicationDbContext db,
    AdminModerationService moderation,
    UserManager<ApplicationUser> userManager,
    IWebHostEnvironment env) : Controller
{
    // "ongoing" (default, oldest first) or "all" (newest first)
    public async Task<IActionResult> Index(string filter = "ongoing")
    {
        var query = db.TutoringTransactions.AsNoTracking()
            .Include(t => t.Request).Include(t => t.Student).Include(t => t.Tutor)
            .AsQueryable();

        var sessions = filter == "all"
            ? await query.OrderByDescending(t => t.AcceptedAt).Take(200).ToListAsync()
            : await query.Where(t => t.Status == TransactionStatus.Ongoing)
                         .OrderBy(t => t.StartedAt ?? t.AcceptedAt).ToListAsync();

        ViewData["Filter"] = filter == "all" ? "all" : "ongoing";
        return View(sessions);
    }

    public async Task<IActionResult> Details(long id)
    {
        var t = await db.TutoringTransactions.AsNoTracking()
            .Include(x => x.Request).ThenInclude(r => r.Subjects).ThenInclude(s => s.Subject)
            .Include(x => x.Student).Include(x => x.Tutor).Include(x => x.Payments)
            .AsSplitQuery()
            .FirstOrDefaultAsync(x => x.Id == id);
        if (t == null) return NotFound();

        return View(new AdminSessionDetailsViewModel
        {
            Session = t,
            Student = Standing(t.Student, "Student"),
            Tutor = Standing(t.Tutor, "Tutor"),
            Materials = await db.SessionMaterials.AsNoTracking()
                .Where(m => m.TransactionId == id).OrderByDescending(m => m.UploadedAt).ToListAsync(),
            Reports = await db.SupportTickets.AsNoTracking()
                .Where(s => s.TransactionId == id).OrderByDescending(s => s.CreatedAt).ToListAsync()
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> End(long id, CloseOutcome? outcome, string? reason)
    {
        var result = await moderation.ForceEndAsync(id, outcome, reason);
        if (result.IsNotFound) return NotFound();
        return Done(id, result, "Session ended. Both users were notified.", 0);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Ban(long id, string userId, string? reason)
    {
        var user = await PartyAsync(id, userId);
        if (user == null) return NotFound();

        var (result, ended) = await moderation.BanAsync(user, reason, userManager.GetUserId(User)!);
        return Done(id, result, $"{user.UserName} was banned.", ended);
    }

    // Admin can open any payment proof / material (the normal endpoints are for the two parties only)
    public async Task<IActionResult> Proof(long id)
    {
        var path = await db.TransactionPayments.Where(p => p.Id == id)
            .Select(p => p.ProofPath).FirstOrDefaultAsync();
        if (path == null) return NotFound();

        Response.Headers["X-Content-Type-Options"] = "nosniff";
        return PrivateFiles.Serve(this, env, path);
    }

    public async Task<IActionResult> Material(long id)
    {
        var m = await db.SessionMaterials.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (m == null) return NotFound();

        Response.Headers["X-Content-Type-Options"] = "nosniff";
        return PrivateFiles.Serve(this, env, m.FilePath, m.FileName);
    }

    // ---------- helpers ----------

    // Only the student or tutor of THIS session can be banned from its page
    private async Task<ApplicationUser?> PartyAsync(long sessionId, string userId)
    {
        var isParty = await db.TutoringTransactions.AnyAsync(t =>
            t.Id == sessionId && (t.StudentId == userId || t.TutorId == userId));
        return isParty ? await userManager.FindByIdAsync(userId) : null;
    }

    private static PartyStanding Standing(ApplicationUser u, string role) => new()
    {
        User = u,
        Role = role,
        State = u.LockoutEnd != null && u.LockoutEnd > DateTimeOffset.UtcNow.AddYears(50) ? "Banned" : "Active"
    };

    private IActionResult Done(long id, ServiceResult result, string ok, int ended)
    {
        TempData[result.Succeeded ? "Success" : "Error"] = result.Succeeded
            ? ok + (ended > 0 ? $" {ended} ongoing session(s) ended." : "")
            : result.Error;
        return RedirectToAction(nameof(Details), new { id });
    }
}