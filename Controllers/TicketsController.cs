using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PALearn.Data;
using PALearn.Models;
using PALearn.Models.ViewModels;

namespace PALearn.Controllers;

[Authorize(Roles = Roles.Student)]   // tutors keep the Student role too
public class TicketsController(
    ApplicationDbContext db,
    UserManager<ApplicationUser> userManager) : Controller
{
    // MY REPORTS
    public async Task<IActionResult> Index()
    {
        var userId = userManager.GetUserId(User)!;

        var mine = await db.SupportTickets
            .Include(t => t.ReportedUser)
            .Where(t => t.CustomerId == userId)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();

        // dismissed reports about me (with the admin's note)
        ViewData["Against"] = await db.SupportTickets
            .Where(t => t.ReportedUserId == userId
                     && t.Status == TicketStatus.Closed
                     && t.AdminNote != null)
            .OrderByDescending(t => t.ResolvedAt)
            .ToListAsync();

        return View(mine);
    }

    // FILE A COMPLAINT (from a session)
    [HttpGet]
    public async Task<IActionResult> Create(long transactionId)
    {
        var t = await LoadSessionAsync(transactionId);
        if (t == null) return NotFound();

        if (await HasOpenTicketAsync(transactionId))
        {
            TempData["Error"] = "You already have an open report for this session.";
            return RedirectToAction(nameof(Index));
        }

        return View(BuildForm(t, ""));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TicketFormViewModel vm)
    {
        var t = await LoadSessionAsync(vm.TransactionId);
        if (t == null) return NotFound();

        if (await HasOpenTicketAsync(vm.TransactionId))
        {
            TempData["Error"] = "You already have an open report for this session.";
            return RedirectToAction(nameof(Index));
        }

        var userId = userManager.GetUserId(User)!;
        var other = t.StudentId == userId ? t.Tutor : t.Student;

        // keep the display fields when the form is shown again
        vm.OtherName = Name(other);
        vm.Receipt = Receipt(t);
        if (!ModelState.IsValid) return View(vm);

        db.SupportTickets.Add(new SupportTicket
        {
            CustomerId = userId,
            ReportedUserId = other.Id,
            TransactionId = t.Id,
            Title = $"Complaint about {Name(other)}",
            Description = vm.Description.Trim()
        });
        await db.SaveChangesAsync();

        TempData["Success"] = "Your report was sent to the admin.";
        return RedirectToAction(nameof(Index));
    }

    // ---------- helpers ----------

    // only the student or the tutor of that session
    private async Task<TutoringTransaction?> LoadSessionAsync(long id)
    {
        var userId = userManager.GetUserId(User);
        return await db.TutoringTransactions
            .Include(t => t.Student)
            .Include(t => t.Tutor)
            .FirstOrDefaultAsync(t => t.Id == id && (t.StudentId == userId || t.TutorId == userId));
    }

    private async Task<bool> HasOpenTicketAsync(long transactionId)
    {
        var userId = userManager.GetUserId(User);
        return await db.SupportTickets.AnyAsync(t =>
            t.CustomerId == userId && t.TransactionId == transactionId
            && (t.Status == TicketStatus.Open || t.Status == TicketStatus.InProgress));
    }

    private TicketFormViewModel BuildForm(TutoringTransaction t, string description)
    {
        var userId = userManager.GetUserId(User);
        var other = t.StudentId == userId ? t.Tutor : t.Student;
        return new TicketFormViewModel
        {
            TransactionId = t.Id,
            Description = description,
            OtherName = Name(other),
            Receipt = Receipt(t)
        };
    }

    private static string Name(ApplicationUser u) =>
        string.IsNullOrWhiteSpace(u.FullName) ? (u.UserName ?? "") : u.FullName;

    private static string Receipt(TutoringTransaction t) =>
        $"PAL-{t.AcceptedAt:yyyyMMdd}-{t.Id:X6}";
}