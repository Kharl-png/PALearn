using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PALearn.Data;
using PALearn.Models;
using PALearn.Services;

namespace PALearn.Controllers;

[Authorize(Roles = Roles.Admin)]
public class AdminVerificationsController(
    ApplicationDbContext db,
    NotificationService notifications,
    UserManager<ApplicationUser> userManager,
    IWebHostEnvironment env) : Controller
{
    // PAGE 1: "Verifications" (BasicCredentials)
    public Task<IActionResult> Index(VerificationStatus status = VerificationStatus.Pending)
        => List(VerificationType.BasicCredential, status,
                title: "Student verifications", listAction: nameof(Index), fileLabel: "View COR");

    // PAGE 2: "Tutor applications" (TutorCredentials)
    public Task<IActionResult> Tutors(VerificationStatus status = VerificationStatus.Pending)
        => List(VerificationType.TutorCredential, status,
                title: "Tutor applications", listAction: nameof(Tutors), fileLabel: "View CV");

    private async Task<IActionResult> List(
        VerificationType type, VerificationStatus status,
        string title, string listAction, string fileLabel)
    {
        var requests = await db.VerificationRequests
            .Include(v => v.Applicant)
            .Include(v => v.ReviewedBy)
            .Where(v => v.Type == type && v.Status == status)
            .OrderBy(v => v.CreatedAt)
            .ToListAsync();

        ViewData["Title"] = title;
        ViewData["Status"] = status;
        ViewData["ListAction"] = listAction;
        ViewData["FileLabel"] = fileLabel;
        return View("List", requests);
    }

    // PROTECTED FILE VIEWER (unchanged)
    public async Task<IActionResult> ViewFile(long id)
    {
        var request = await db.VerificationRequests.FindAsync(id);
        if (request == null) return NotFound();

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

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(long id)
    {
        var request = await db.VerificationRequests
            .Include(v => v.Applicant)
            .FirstOrDefaultAsync(v => v.Id == id);
        if (request == null) return NotFound();

        if (request.Status != VerificationStatus.Pending)
        {
            TempData["Error"] = "This request was already reviewed.";
            return BackToList(request.Type);
        }

        request.Status = VerificationStatus.Approved;
        request.RejectionReason = null;
        request.ReviewedById = userManager.GetUserId(User);
        request.ReviewedAt = DateTime.UtcNow;
        if (request.Type != VerificationType.TutorCredential)
            request.Applicant.IsVerified = true;

        await db.SaveChangesAsync();

        // Tutor credentials approved -> grant the Tutor role
        if (request.Type == VerificationType.TutorCredential &&
            !await userManager.IsInRoleAsync(request.Applicant, Roles.Tutor))
        {
            await userManager.AddToRoleAsync(request.Applicant, Roles.Tutor);
        }

        if (request.Type == VerificationType.TutorCredential)
            await notifications.NotifyAsync(request.ApplicantId, NotificationType.Verification,
                "Your tutor application was approved. You can now find requests.",
                Url.Action("Index", "BrowseRequests")!);

        TempData["Success"] = $"{request.Applicant.UserName} was approved.";
        return BackToList(request.Type);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(long id, string? reason)
    {
        var request = await db.VerificationRequests
            .Include(v => v.Applicant)
            .FirstOrDefaultAsync(v => v.Id == id);
        if (request == null) return NotFound();

        if (request.Status != VerificationStatus.Pending)
        {
            TempData["Error"] = "This request was already reviewed.";
            return BackToList(request.Type);
        }

        reason = reason?.Trim();
        if (string.IsNullOrEmpty(reason))
        {
            TempData["Error"] = "Please enter a reason for rejecting.";
            return BackToList(request.Type);
        }
        if (reason.Length > 500)
        {
            TempData["Error"] = "The reason cannot exceed 500 characters.";
            return BackToList(request.Type);
        }

        request.Status = VerificationStatus.Rejected;
        request.RejectionReason = reason;
        request.ReviewedById = userManager.GetUserId(User);
        request.ReviewedAt = DateTime.UtcNow;
        if (request.Type != VerificationType.TutorCredential)
            request.Applicant.IsVerified = false;

        await db.SaveChangesAsync();

        if (request.Type == VerificationType.TutorCredential)
            await notifications.NotifyAsync(request.ApplicantId, NotificationType.Verification,
                $"Your tutor application was rejected: {reason}",
                Url.Action("Apply", "BecomeTutor")!);

        TempData["Success"] = $"{request.Applicant.UserName}'s request was rejected.";
        return BackToList(request.Type);
    }

    private IActionResult BackToList(VerificationType type)
        => RedirectToAction(type == VerificationType.TutorCredential
            ? nameof(Tutors) : nameof(Index));
}