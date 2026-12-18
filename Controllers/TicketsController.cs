using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PALearn.Data;
using PALearn.Infrastructures;
using PALearn.Models;
using PALearn.Models.ViewModels;

namespace PALearn.Controllers;

[Authorize(Roles = Roles.Student)]   // tutors keep the Student role too
public class TicketsController(
    ApplicationDbContext db,
    UserManager<ApplicationUser> userManager,
    IWebHostEnvironment env) : Controller
{
    private static readonly string[] AllowedExt = [".jpg", ".jpeg", ".png", ".webp"];
    private const long MaxFileBytes = 5 * 1024 * 1024;   // 5 MB each
    private const int MaxFiles = 5;

    // MY REPORTS
    public async Task<IActionResult> Index()
    {
        var userId = userManager.GetUserId(User)!;

        var mine = await db.SupportTickets
            .Include(t => t.ReportedUser)
            .Include(t => t.Transaction)
            .Include(t => t.Attachments)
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

    // FILE A REPORT: /Tickets/Create?transactionId=5  or  /Tickets/Create?username=demo.carlo
    [HttpGet]
    public async Task<IActionResult> Create(long? transactionId, string? username)
    {
        var (other, t) = await ResolveTargetAsync(transactionId, username);
        if (other == null) return NotFound();

        if (await HasOpenTicketAsync(t?.Id, other.Id))
        {
            TempData["Error"] = "You already have an open report for this.";
            return RedirectToAction(nameof(Index));
        }

        return View(new TicketFormViewModel
        {
            TransactionId = t?.Id,
            ReportedUsername = t == null ? other.UserName : null,
            OtherName = Name(other),
            Receipt = t == null ? null : Receipt(t)
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TicketFormViewModel vm)
    {
        var (other, t) = await ResolveTargetAsync(vm.TransactionId, vm.ReportedUsername);
        if (other == null) return NotFound();

        if (await HasOpenTicketAsync(t?.Id, other.Id))
        {
            TempData["Error"] = "You already have an open report for this.";
            return RedirectToAction(nameof(Index));
        }

        vm.IsGeneralSupport = false;
        return await SaveTicketAsync(vm, other, t);
    }

    [HttpGet]
    public IActionResult CreateSupport() => View("Create", new TicketFormViewModel { IsGeneralSupport = true });

    [HttpPost, ValidateAntiForgeryToken]
    public Task<IActionResult> CreateSupport(TicketFormViewModel vm)
    {
        vm.IsGeneralSupport = true;
        vm.TransactionId = null;
        vm.ReportedUsername = null;
        return SaveTicketAsync(vm, null, null);
    }

    private async Task<IActionResult> SaveTicketAsync(
        TicketFormViewModel vm, ApplicationUser? other, TutoringTransaction? transaction)
    {
        vm.OtherName = other == null ? "PALearn Support" : Name(other);
        vm.Receipt = transaction == null ? null : Receipt(transaction);

        var files = (vm.Images ?? new()).Where(f => f.Length > 0).ToList();
        if (files.Count > MaxFiles)
            ModelState.AddModelError(nameof(vm.Images), $"You can attach up to {MaxFiles} images.");
        foreach (var f in files)
        {
            var ext = Path.GetExtension(f.FileName).ToLowerInvariant();
            if (!AllowedExt.Contains(ext))
                ModelState.AddModelError(nameof(vm.Images), "Only JPG, PNG, or WebP images are allowed.");
            else if (f.Length > MaxFileBytes)
                ModelState.AddModelError(nameof(vm.Images), "Each image must be 5 MB or smaller.");
        }
        if (!ModelState.IsValid) return View("Create", vm);

        var title = string.IsNullOrWhiteSpace(vm.Title)
            ? other == null ? "Customer support request" : $"Complaint about {Name(other)}"
            : vm.Title.Trim();
        var ticket = new SupportTicket
        {
            CustomerId = userManager.GetUserId(User)!,
            ReportedUserId = other?.Id,
            TransactionId = transaction?.Id,
            Title = title,
            Description = vm.Description.Trim()
        };

        var folder = Path.Combine(env.ContentRootPath, "PrivateUploads", "support");
        Directory.CreateDirectory(folder);
        foreach (var f in files)
        {
            var stored = $"{Guid.NewGuid()}{Path.GetExtension(f.FileName).ToLowerInvariant()}";
            await using (var stream = System.IO.File.Create(Path.Combine(folder, stored)))
                await f.CopyToAsync(stream);
            ticket.Attachments.Add(new TicketAttachment { FilePath = Path.Combine("support", stored) });
        }

        db.SupportTickets.Add(ticket);
        await db.SaveChangesAsync();

        TempData["Success"] = other == null
            ? "Your support request was sent to the admin."
            : "Your report was sent to the admin.";
        return RedirectToAction(nameof(Index));
    }

    // VIEW AN ATTACHMENT: only the person who filed the ticket
    public async Task<IActionResult> Attachment(long id)
    {
        var me = userManager.GetUserId(User);
        var a = await db.TicketAttachments
            .FirstOrDefaultAsync(x => x.Id == id && x.Ticket.CustomerId == me);
        if (a == null) return NotFound();
        return PrivateFiles.Serve(this, env, a.FilePath);
    }

    // ---------- helpers ----------

    // Works out who is being reported, and the session if there is one
    private async Task<(ApplicationUser? Other, TutoringTransaction? Session)> ResolveTargetAsync(
        long? transactionId, string? username)
    {
        var me = userManager.GetUserId(User);

        if (transactionId != null)
        {
            var t = await LoadSessionAsync(transactionId.Value);
            if (t == null) return (null, null);
            return (t.StudentId == me ? t.Tutor : t.Student, t);
        }

        if (!string.IsNullOrWhiteSpace(username))
        {
            var u = await userManager.FindByNameAsync(username);
            if (u == null || u.Id == me) return (null, null);
            return (u, null);
        }

        return (null, null);
    }

    // only the student or the tutor of that session
    private async Task<TutoringTransaction?> LoadSessionAsync(long id)
    {
        var userId = userManager.GetUserId(User);
        return await db.TutoringTransactions
            .Include(t => t.Student)
            .Include(t => t.Tutor)
            .FirstOrDefaultAsync(t => t.Id == id && (t.StudentId == userId || t.TutorId == userId));
    }

    private async Task<bool> HasOpenTicketAsync(long? transactionId, string reportedUserId)
    {
        var userId = userManager.GetUserId(User);
        return await db.SupportTickets.AnyAsync(t =>
            t.CustomerId == userId
            && t.ReportedUserId == reportedUserId
            && t.TransactionId == transactionId
            && (t.Status == TicketStatus.Open || t.Status == TicketStatus.InProgress));
    }

    private static string Name(ApplicationUser u) =>
        string.IsNullOrWhiteSpace(u.FullName) ? (u.UserName ?? "") : u.FullName;

    private static string Receipt(TutoringTransaction t) =>
        $"PAL-{t.AcceptedAt:yyyyMMdd}-{t.Id:X6}";
}