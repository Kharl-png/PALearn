using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PALearn.Data;
using PALearn.Models;

namespace PALearn.Controllers;

[Authorize(Roles = Roles.Admin)]
public class AdminVerificationsController(
    ApplicationDbContext db,
    UserManager<ApplicationUser> userManager,
    IWebHostEnvironment env) : Controller
{
    // LIST (pending by default, oldest first)
    public async Task<IActionResult> Index(VerificationStatus status = VerificationStatus.Pending)
    {
        var requests = await db.VerificationRequests
            .Include(v => v.Applicant)
            .Where(v => v.Status == status)
            .OrderBy(v => v.CreatedAt)
            .ToListAsync();

        ViewData["Status"] = status;
        return View(requests);
    }

    // DETAILS (file preview + approve/reject forms)
    public async Task<IActionResult> Details(long id)
    {
        var request = await db.VerificationRequests
            .Include(v => v.Applicant)
            .Include(v => v.ReviewedBy)
            .FirstOrDefaultAsync(v => v.Id == id);

        if (request == null) return NotFound();
        return View(request);
    }

    // PROTECTED FILE VIEWER: takes a request id, never a path from the URL
    public async Task<IActionResult> ViewFile(long id)
    {
        var request = await db.VerificationRequests.FindAsync(id);
        if (request == null) return NotFound();

        var root = Path.GetFullPath(Path.Combine(env.ContentRootPath, "PrivateUploads"));
        var fullPath = Path.GetFullPath(Path.Combine(root, request.FilePath));

        // Safety: the file must really be inside PrivateUploads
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
        return PhysicalFile(fullPath, contentType); // shows inline in the browser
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
        {
            TempData["Error"] = "This request was already reviewed.";
            return RedirectToAction(nameof(Details), new { id });
        }

        request.Status = VerificationStatus.Approved;
        request.RejectionReason = null;
        request.ReviewedById = userManager.GetUserId(User);
        request.ReviewedAt = DateTime.UtcNow;
        request.Applicant.IsVerified = true;

        await db.SaveChangesAsync();

        TempData["Success"] = $"{request.Applicant.UserName} was verified.";
        return RedirectToAction(nameof(Index));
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
        {
            TempData["Error"] = "This request was already reviewed.";
            return RedirectToAction(nameof(Details), new { id });
        }

        reason = reason?.Trim();
        if (string.IsNullOrEmpty(reason))
        {
            TempData["Error"] = "Please enter a reason for rejecting.";
            return RedirectToAction(nameof(Details), new { id });
        }
        if (reason.Length > 500)
        {
            TempData["Error"] = "The reason cannot exceed 500 characters.";
            return RedirectToAction(nameof(Details), new { id });
        }

        request.Status = VerificationStatus.Rejected;
        request.RejectionReason = reason;
        request.ReviewedById = userManager.GetUserId(User);
        request.ReviewedAt = DateTime.UtcNow;
        request.Applicant.IsVerified = false;

        await db.SaveChangesAsync();

        TempData["Success"] = $"{request.Applicant.UserName}'s request was rejected.";
        return RedirectToAction(nameof(Index));
    }
}