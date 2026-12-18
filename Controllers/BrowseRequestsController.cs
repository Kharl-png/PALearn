using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PALearn.Data;
using PALearn.Infrastructures;
using PALearn.Models;
using PALearn.Services;
using PALearn.Models.ViewModels;

namespace PALearn.Controllers;

[Authorize(Roles = Roles.Tutor)]
public class BrowseRequestsController(
    ApplicationDbContext db,
    NotificationService notifications,
    UserManager<ApplicationUser> userManager) : Controller
{
    // BROWSE + FILTERS
    public async Task<IActionResult> Index(
        string? search, string? subjectId, Modality? modality, LocationType? location,
        decimal? minBudget, decimal? maxBudget, bool matchMySubjects = false)
    {
        var userId = userManager.GetUserId(User)!;

        var query = db.TutoringRequests
            .Include(r => r.Subjects).ThenInclude(s => s.Subject)
            .Include(r => r.Applications)
            .Include(r => r.Author)
            .Where(r => r.Status == RequestStatus.Open
                     && !r.IsArchived
                     && r.AuthorId != userId);

        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim();
            query = query.Where(r => r.Title.Contains(search)
                                  || (r.Description != null && r.Description.Contains(search)));
        }
        if (!string.IsNullOrEmpty(subjectId))
            query = query.Where(r => r.Subjects.Any(s => s.SubjectId == subjectId));
        if (modality != null)
            query = query.Where(r => r.Modality == modality);
        if (location != null)
            query = query.Where(r => r.Location == location);
        if (minBudget != null)
            query = query.Where(r => r.Budget >= minBudget);
        if (maxBudget != null)
            query = query.Where(r => r.Budget <= maxBudget);

        if (matchMySubjects)
        {
            var mine = await db.UserSubjects
                .Where(us => us.UserId == userId)
                .Select(us => us.SubjectId)
                .ToListAsync();
            query = query.Where(r => r.Subjects.Any(s => mine.Contains(s.SubjectId)));
        }

        var vm = new BrowseRequestsViewModel
        {
            Requests = await query.OrderByDescending(r => r.CreatedAt).Take(100).ToListAsync(),
            AppliedRequestIds = (await db.TutorApplications
                .Where(a => a.ApplicantId == userId)
                .Select(a => a.RequestId)
                .ToListAsync()).ToHashSet(),
            Subjects = await db.Subjects
                .OrderBy(s => s.Name)
                .Select(s => new SelectListItem(s.Name, s.Id))
                .ToListAsync(),
            Search = search,
            SubjectId = subjectId,
            Modality = modality,
            Location = location,
            MinBudget = minBudget,
            MaxBudget = maxBudget,
            MatchMySubjects = matchMySubjects
        };
        return View(vm);
    }

    // REQUEST DETAILS
    public async Task<IActionResult> Details(long id)
    {
        var userId = userManager.GetUserId(User)!;

        var request = await db.TutoringRequests
            .Include(r => r.Subjects).ThenInclude(s => s.Subject)
            .Include(r => r.Author)
            .FirstOrDefaultAsync(r => r.Id == id);
        if (request == null) return NotFound();

        var myApplication = await db.TutorApplications
            .FirstOrDefaultAsync(a => a.RequestId == id && a.ApplicantId == userId);

        // Closed requests are only visible to tutors who already applied to them
        if ((request.Status != RequestStatus.Open || request.IsArchived) && myApplication == null)
            return NotFound();

        ViewData["MyApplication"] = myApplication;

        var activeSessions = await db.TutoringTransactions
            .Include(t => t.Request)
            .Where(t => t.TutorId == userId && t.RequestId != id && t.Status == TransactionStatus.Ongoing)
            .ToListAsync();
        var scheduleConflicts = activeSessions
            .Where(t => ScheduleConflicts.HasConflict(
                request.ScheduleDaysMask, request.ScheduleStart, request.ScheduleEnd,
                t.Request.ScheduleDaysMask, t.Request.ScheduleStart, t.Request.ScheduleEnd))
            .Select(t => $"{t.Request.Title} ({ScheduleConflicts.Format(t.Request.ScheduleDaysMask, t.Request.ScheduleStart, t.Request.ScheduleEnd)})")
            .ToList();
        ViewData["ScheduleConflicts"] = scheduleConflicts;

        return View(request);
    }

    // APPLY (one per request)
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Apply(long id, string? message)
    {
        var userId = userManager.GetUserId(User)!;

        var request = await db.TutoringRequests.FirstOrDefaultAsync(r => r.Id == id);
        if (request == null) return NotFound();

        if (request.AuthorId == userId)
            return Fail(id, "You can't apply to your own request.");
        if (request.Status != RequestStatus.Open || request.IsArchived)
            return Fail(id, "This request is no longer open.");
        if (await db.TutorApplications.AnyAsync(a => a.RequestId == id && a.ApplicantId == userId))
            return Fail(id, "You already applied to this request.");

        message = message?.Trim();
        if (string.IsNullOrEmpty(message) || message.Length < 10 || message.Length > 1000)
            return Fail(id, "Your message must be between 10 and 1000 characters.");

        var activeSessions = await db.TutoringTransactions
            .Include(t => t.Request)
            .Where(t => t.TutorId == userId && t.RequestId != id && t.Status == TransactionStatus.Ongoing)
            .ToListAsync();
        var conflicts = activeSessions
            .Where(t => ScheduleConflicts.HasConflict(
                request.ScheduleDaysMask, request.ScheduleStart, request.ScheduleEnd,
                t.Request.ScheduleDaysMask, t.Request.ScheduleStart, t.Request.ScheduleEnd))
            .Select(t => t.Request.Title)
            .ToList();

        db.TutorApplications.Add(new TutorApplication
        {
            RequestId = id,
            ApplicantId = userId,
            Message = message
        });

        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            // two clicks at once hit the unique index
            return Fail(id, "You already applied to this request.");
        }

        var applicant = await userManager.GetUserAsync(User);
        await notifications.NotifyAsync(request.AuthorId, NotificationType.RequestApplication,
            $"{applicant!.FullName} applied to \"{request.Title}\"",
            Url.Action("Details", "TutoringRequests", new { id })!);

        TempData["Success"] = "Your application was sent.";
        if (conflicts.Count > 0)
        {
            TempData["Warning"] = $"Your application was sent, but this schedule overlaps with your ongoing session(s): {string.Join(", ", conflicts)}.";
            return RedirectToAction(nameof(Details), new { id });
        }

        return RedirectToAction("Index", "MyApplications");
    }

    private IActionResult Fail(long id, string error)
    {
        TempData["Error"] = error;
        return RedirectToAction(nameof(Details), new { id });
    }
}