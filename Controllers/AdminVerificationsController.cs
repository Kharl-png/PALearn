using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PALearn.Data;
using PALearn.Models;
using PALearn.Models.ViewModels;

namespace PALearn.Controllers;

[Authorize(Roles = Roles.Admin)]
public class AdminVerificationsController(
    ApplicationDbContext db,
    UserManager<ApplicationUser> userManager,
    IWebHostEnvironment env) : Controller
{
    // STUDENT VERIFICATIONS (COR)
    public Task<IActionResult> Index(VerificationStatus status = VerificationStatus.Pending)
        => ListAsync(VerificationType.BasicCredential, status, "Student verifications", nameof(Index));

    // TUTOR APPLICATIONS
    public Task<IActionResult> Tutors(VerificationStatus status = VerificationStatus.Pending)
        => ListAsync(VerificationType.TutorCredential, status, "Tutor applications", nameof(Tutors));

    private async Task<IActionResult> ListAsync(
        VerificationType type, VerificationStatus status, string title, string actionName)
    {
        var query = db.VerificationRequests
            .Include(v => v.Applicant)
            .Include(v => v.ReviewedBy)
            .Where(v => v.Type == type && v.Status == status);

        // pending: oldest first (fair queue). reviewed: most recent first
        var requests = status == VerificationStatus.Pending
            ? await query.OrderBy(v => v.CreatedAt).ToListAsync()
            : await query.OrderByDescending(v => v.ReviewedAt).ToListAsync();

        var counts = await db.VerificationRequests
            .Where(v => v.Type == type)
            .GroupBy(v => v.Status)
            .Select(g => new { g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Key, x => x.Count);

        // subjects each tutor applicant chose
        var subjectsByUser = new Dictionary<string, List<string>>();
        if (type == VerificationType.TutorCredential && requests.Count > 0)
        {
            var ids = requests.Select(r => r.ApplicantId).Distinct().ToList();
            var rows = await (from us in db.UserSubjects
                              join s in db.Subjects on us.SubjectId equals s.Id
                              where ids.Contains(us.UserId)
                              orderby s.Name
                              select new { us.UserId, s.Name }).ToListAsync();
            subjectsByUser = rows.GroupBy(x => x.UserId)
                                 .ToDictionary(g => g.Key, g => g.Select(x => x.Name).ToList());
        }

        var vm = new VerificationListViewModel
        {
            Title = title,
            ActionName = actionName,
            Type = type,
            Status = status,
            Requests = requests,
            SubjectsByUser = subjectsByUser,
            Counts = counts
        };
        return View("List", vm);
    }

    // PROTECTED FILE VIEWER: takes a request id, never a path from the URL
    public async Task<IActionResult> ViewFile(long id)
    {
        var request = await db.VerificationRequests.FindAsync(id);
        if (request == null || string.IsNullOrEmpty(request.FilePath)) return NotFound();

        var root = Path.GetFullPath(Path.Combine(env.ContentRootPath, "PrivateUploads"));
        var fullPath = Path.GetFullPath(Path.Combine(root, request.FilePath));

        if (!fullPath.StartsWith(root + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
            return NotFound();
        if (!System.IO.File.Exists(fullPath))
            return NotFound();

        var contentType = Path.GetExtension(fullPath).ToLowerInvariant() switch
        {
            ".pdf" => "application/pdf",
            ".png" => "image/png",
            ".jpg" or ".jpeg" => "image/jpeg",
            _ => "application/octet-stream"
        };

        Response.Headers["X-Content-Type-Options"] = "nosniff";
        return PhysicalFile(fullPath, contentType);
    }

    // APPROVE
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(long id)
    {
        var request = await db.VerificationRequests
            .Include(v => v.Applicant)
            .FirstOrDefaultAsync(v => v.Id == id);
        if (request == null) return NotFound();

        if (request.Status != VerificationStatus.Pending)
            return Done(request.Type, "This request was already reviewed.", error: true);

        request.Status = VerificationStatus.Approved;
        request.RejectionReason = null;
        request.ReviewedById = userManager.GetUserId(User);
        request.ReviewedAt = DateTime.UtcNow;

        var message = $"{request.Applicant.UserName} was verified.";

        if (request.Type == VerificationType.TutorCredential)
        {
            // keeps the Student role, adds Tutor
            if (!await userManager.IsInRoleAsync(request.Applicant, Roles.Tutor))
                await userManager.AddToRoleAsync(request.Applicant, Roles.Tutor);
            await userManager.UpdateSecurityStampAsync(request.Applicant);
            message = $"{request.Applicant.UserName} is now a tutor.";
        }
        else
        {
            request.Applicant.IsVerified = true;
        }

        await db.SaveChangesAsync();
        return Done(request.Type, message);
    }

    // REJECT (reason required)
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(long id, string? reason)
    {
        var request = await db.VerificationRequests
            .Include(v => v.Applicant)
            .FirstOrDefaultAsync(v => v.Id == id);
        if (request == null) return NotFound();

        if (request.Status != VerificationStatus.Pending)
            return Done(request.Type, "This request was already reviewed.", error: true);

        reason = reason?.Trim();
        if (string.IsNullOrEmpty(reason))
            return Done(request.Type, "Please enter a reason for rejecting.", error: true);
        if (reason.Length > 500)
            return Done(request.Type, "The reason cannot exceed 500 characters.", error: true);

        request.Status = VerificationStatus.Rejected;
        request.RejectionReason = reason;
        request.ReviewedById = userManager.GetUserId(User);
        request.ReviewedAt = DateTime.UtcNow;

        // A rejected tutor application must NOT un-verify the student account
        if (request.Type != VerificationType.TutorCredential)
            request.Applicant.IsVerified = false;

        await db.SaveChangesAsync();
        return Done(request.Type, $"{request.Applicant.UserName}'s request was rejected.");
    }

    // back to the correct list (students or tutors)
    private IActionResult Done(VerificationType type, string message, bool error = false)
    {
        TempData[error ? "Error" : "Success"] = message;
        return RedirectToAction(type == VerificationType.TutorCredential ? nameof(Tutors) : nameof(Index));
    }
}