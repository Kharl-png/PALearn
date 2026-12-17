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

[Authorize(Roles = Roles.Student)]   // tutors keep the Student role, so they can post too
public class TutoringRequestsController(
    ApplicationDbContext db,
    NotificationService notifications,
    UserManager<ApplicationUser> userManager) : Controller
{
    // MY REQUESTS
    public async Task<IActionResult> Index(bool showArchived = false)
    {
        var userId = userManager.GetUserId(User);

        var requests = await db.TutoringRequests
            .Include(r => r.Subjects).ThenInclude(s => s.Subject)
            .Include(r => r.Applications)
            .Where(r => r.AuthorId == userId && r.IsArchived == showArchived)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

        ViewData["ShowArchived"] = showArchived;
        return View(requests);
    }

    // CREATE
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var user = await userManager.GetUserAsync(User);
        if (user == null) return Challenge();
        if (!user.IsVerified)
        {
            TempData["Error"] = "Your account must be verified before you can post a request.";
            return RedirectToAction(nameof(Index));
        }

        var vm = new RequestFormViewModel();
        await LoadSubjectsAsync(vm, null);
        return View(vm);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(RequestFormViewModel vm)
    {
        var user = await userManager.GetUserAsync(User);
        if (user == null) return Challenge();
        if (!user.IsVerified) return Forbid();

        await ValidateSubjectAsync(vm, null);
        ValidateSchedule(vm);
        if (!ModelState.IsValid)
        {
            await LoadSubjectsAsync(vm, null);
            return View(vm);
        }

        var request = new TutoringRequest
        {
            AuthorId = user.Id,
            Title = vm.Title.Trim(),
            Description = vm.Description?.Trim(),
            DurationValue = vm.DurationValue,
            DurationUnit = vm.DurationUnit,
            Location = vm.Location,
            Modality = vm.Modality,
            Budget = vm.Budget,
            StruggleLevel = vm.StruggleLevel,
            ScheduleDaysMask = ScheduleConflicts.ToMask(vm.ScheduleDays),
            ScheduleStart = vm.ScheduleStart,
            ScheduleEnd = vm.ScheduleEnd
            // Status = Open, IsArchived = false, CreatedAt = now (model defaults)
        };
        request.Subjects.Add(new RequestSubject { SubjectId = vm.SubjectId! });

        db.TutoringRequests.Add(request);
        await db.SaveChangesAsync();

        TempData["Success"] = "Your request was posted.";
        return RedirectToAction(nameof(Index));
    }

    // EDIT (only while Open)
    [HttpGet]
    public async Task<IActionResult> Edit(long id)
    {
        var request = await GetOwnRequestAsync(id);
        if (request == null) return NotFound();

        if (request.Status != RequestStatus.Open)
        {
            TempData["Error"] = "Only open requests can be edited.";
            return RedirectToAction(nameof(Index));
        }

        var currentSubject = request.Subjects.FirstOrDefault()?.SubjectId;
        var vm = new RequestFormViewModel
        {
            Id = request.Id,
            SubjectId = currentSubject,
            Title = request.Title,
            Description = request.Description,
            DurationValue = request.DurationValue,
            DurationUnit = request.DurationUnit,
            Location = request.Location,
            Modality = request.Modality,
            Budget = request.Budget,
            StruggleLevel = request.StruggleLevel,
            ScheduleDays = ScheduleConflicts.GetDays(request.ScheduleDaysMask).ToList(),
            ScheduleStart = request.ScheduleStart,
            ScheduleEnd = request.ScheduleEnd
        };
        await LoadSubjectsAsync(vm, currentSubject);
        return View(vm);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(long id, RequestFormViewModel vm)
    {
        var request = await GetOwnRequestAsync(id);
        if (request == null) return NotFound();

        if (request.Status != RequestStatus.Open)
        {
            TempData["Error"] = "Only open requests can be edited.";
            return RedirectToAction(nameof(Index));
        }

        var currentSubject = request.Subjects.FirstOrDefault()?.SubjectId;
        await ValidateSubjectAsync(vm, currentSubject);
        ValidateSchedule(vm);
        if (!ModelState.IsValid)
        {
            vm.Id = id;
            await LoadSubjectsAsync(vm, currentSubject);
            return View(vm);
        }

        request.Title = vm.Title.Trim();
        request.Description = vm.Description?.Trim();
        request.DurationValue = vm.DurationValue;
        request.DurationUnit = vm.DurationUnit;
        request.Location = vm.Location;
        request.Modality = vm.Modality;
        request.Budget = vm.Budget;
        request.StruggleLevel = vm.StruggleLevel;
        request.ScheduleDaysMask = ScheduleConflicts.ToMask(vm.ScheduleDays);
        request.ScheduleStart = vm.ScheduleStart;
        request.ScheduleEnd = vm.ScheduleEnd;

        // Swap the subject only if it changed (RequestSubject's key includes the subject)
        if (currentSubject != vm.SubjectId)
        {
            foreach (var old in request.Subjects.ToList())
                db.RequestSubjects.Remove(old);
            db.RequestSubjects.Add(new RequestSubject { RequestId = request.Id, SubjectId = vm.SubjectId! });
        }

        await db.SaveChangesAsync();

        TempData["Success"] = "Your request was updated.";
        return RedirectToAction(nameof(Index));
    }

    // DELETE (soft delete: cancels the request and moves it to the archive)
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(long id)
    {
        var userId = userManager.GetUserId(User);
        var request = await db.TutoringRequests
            .Include(r => r.Applications)
            .FirstOrDefaultAsync(r => r.Id == id && r.AuthorId == userId);
        if (request == null) return NotFound();

        if (request.Status == RequestStatus.Matched)
        {
            TempData["Error"] = "A matched request can't be deleted.";
            return RedirectToAction(nameof(Index));
        }

        request.Status = RequestStatus.Cancelled;
        request.IsArchived = true;

        var denied = request.Applications.Where(a => a.Status == ApplicationStatus.Pending).ToList();
        foreach (var app in request.Applications.Where(a => a.Status == ApplicationStatus.Pending))
            app.Status = ApplicationStatus.Denied;

        await db.SaveChangesAsync();

        // tell the applicants whose pending application was just denied
        foreach (var app in denied)
            await NotifyDeniedAsync(app.ApplicantId, request);

        TempData["Success"] = "Your request was deleted and moved to the archive.";
        return RedirectToAction(nameof(Index));
    }

    // ---------- helpers ----------

    // Always filters by the logged-in user, so nobody can touch someone else's request by changing the id in the URL
    private async Task<TutoringRequest?> GetOwnRequestAsync(long id)
    {
        var userId = userManager.GetUserId(User);
        return await db.TutoringRequests
            .Include(r => r.Subjects)
            .FirstOrDefaultAsync(r => r.Id == id && r.AuthorId == userId);
    }

    // Active subjects only, plus the request's current subject even if it was hidden since
    private async Task LoadSubjectsAsync(RequestFormViewModel vm, string? currentSubjectId)
    {
        vm.Subjects = await db.Subjects
            .Where(s => s.IsActive || s.Id == currentSubjectId)
            .OrderBy(s => s.Category).ThenBy(s => s.Name)
            .Select(s => new SelectListItem($"{s.Name} ({s.Id})", s.Id))
            .ToListAsync();
    }

    private async Task ValidateSubjectAsync(RequestFormViewModel vm, string? currentSubjectId)
    {
        if (string.IsNullOrEmpty(vm.SubjectId)) return;   // [Required] already reports this

        var ok = await db.Subjects.AnyAsync(s =>
            s.Id == vm.SubjectId && (s.IsActive || s.Id == currentSubjectId));
        if (!ok)
            ModelState.AddModelError(nameof(vm.SubjectId), "Please choose a valid subject.");


    }

    private void ValidateSchedule(RequestFormViewModel vm)
    {
        vm.ScheduleDays ??= [];
        if (vm.ScheduleDays.Any(day => !Enum.IsDefined(day)))
            ModelState.AddModelError(nameof(vm.ScheduleDays), "Choose valid days of the week.");

        var hasTimes = vm.ScheduleStart.HasValue || vm.ScheduleEnd.HasValue;
        if (vm.ScheduleDays.Count == 0 && hasTimes)
        {
            ModelState.AddModelError(nameof(vm.ScheduleDays), "Choose at least one day for a fixed schedule.");
            return;
        }

        var dayLength = TimeSpan.FromDays(1);
        var invalidTime = (vm.ScheduleStart.HasValue && (vm.ScheduleStart.Value < TimeSpan.Zero || vm.ScheduleStart.Value >= dayLength))
            || (vm.ScheduleEnd.HasValue && (vm.ScheduleEnd.Value < TimeSpan.Zero || vm.ScheduleEnd.Value >= dayLength));
        if (vm.ScheduleDays.Count > 0 &&
            (!vm.ScheduleStart.HasValue || !vm.ScheduleEnd.HasValue || invalidTime || vm.ScheduleStart >= vm.ScheduleEnd))
            ModelState.AddModelError(nameof(vm.ScheduleStart), "Choose a valid start and end time for the selected days.");
    }

    // REQUEST PAGE + APPLICANTS
    public async Task<IActionResult> Details(long id)
    {
        var userId = userManager.GetUserId(User);

        var request = await db.TutoringRequests
            .Include(r => r.Subjects).ThenInclude(s => s.Subject)
            .Include(r => r.Applications.OrderBy(a => a.CreatedAt))
                .ThenInclude(a => a.Applicant)
            .FirstOrDefaultAsync(r => r.Id == id && r.AuthorId == userId);

        if (request == null) return NotFound();   // not yours, or doesn't exist

        var applicantIds = request.Applications.Select(a => a.ApplicantId).Distinct().ToList();
        var activeSessions = await db.TutoringTransactions
            .Include(t => t.Request)
            .Where(t => applicantIds.Contains(t.TutorId)
                && t.RequestId != id && t.Status == TransactionStatus.Ongoing)
            .ToListAsync();
        var scheduleConflicts = request.Applications
            .Where(application => activeSessions.Any(t => t.TutorId == application.ApplicantId
                && ScheduleConflicts.HasConflict(
                    request.ScheduleDaysMask, request.ScheduleStart, request.ScheduleEnd,
                    t.Request.ScheduleDaysMask, t.Request.ScheduleStart, t.Request.ScheduleEnd)))
            .Select(application => application.ApplicantId)
            .ToHashSet();

        ViewData["ScheduleConflicts"] = scheduleConflicts;
        return View(request);
    }

    // DECLINE one applicant
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeclineApplicant(long requestId, long applicationId)
    {
        var userId = userManager.GetUserId(User);

        var application = await db.TutorApplications
            .Include(a => a.Request)
            .FirstOrDefaultAsync(a => a.Id == applicationId
                                   && a.RequestId == requestId
                                   && a.Request.AuthorId == userId);
        if (application == null) return NotFound();

        if (application.Request.Status != RequestStatus.Open
            || application.Status != ApplicationStatus.Pending)
        {
            TempData["Error"] = "This application can no longer be declined.";
            return RedirectToAction(nameof(Details), new { id = requestId });
        }

        application.Status = ApplicationStatus.Denied;
        await db.SaveChangesAsync();

        await NotifyDeniedAsync(application.ApplicantId, application.Request);

        TempData["Success"] = "Applicant declined.";
        return RedirectToAction(nameof(Details), new { id = requestId });
    }

    // ACCEPT one applicant (creates the transaction)
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AcceptApplicant(
        long requestId, long applicationId, decimal fee, decimal downPayment)
    {
        var userId = userManager.GetUserId(User)!;

        var request = await db.TutoringRequests
            .Include(r => r.Applications)
            .FirstOrDefaultAsync(r => r.Id == requestId && r.AuthorId == userId);
        if (request == null) return NotFound();

        var application = request.Applications.FirstOrDefault(a => a.Id == applicationId);
        if (application == null) return NotFound();

        if (request.Status != RequestStatus.Open || request.IsArchived
            || application.Status != ApplicationStatus.Pending)
            return Back(requestId, "This applicant can no longer be accepted.", error: true);

        fee = Math.Round(fee, 2);
        downPayment = Math.Round(downPayment, 2);

        if (fee <= 0 || fee > 999999.99m)
            return Back(requestId, "The agreed fee must be greater than 0.", error: true);
        if (downPayment < 0 || downPayment > fee)
            return Back(requestId, "The upfront payment must be between 0 and the agreed fee.", error: true);

        var now = DateTime.UtcNow;
        var transaction = new TutoringTransaction
        {
            RequestId = request.Id,
            StudentId = userId,
            TutorId = application.ApplicantId,
            Fee = fee,
            DownPayment = downPayment,
            TotalPaid = 0,                                   // only confirmed payments count
            Status = TransactionStatus.Ongoing,
            AcceptedAt = now,
            StartedAt = downPayment == 0 ? now : null        // no upfront needed -> starts now
        };
        if (downPayment > 0)
        {
            transaction.Payments.Add(new TransactionPayment
            {
                Type = PaymentType.Upfront,
                Amount = downPayment,
                Method = "Not specified",
                RecordedById = userId,
                IsConfirmed = false
            });
        }
        db.TutoringTransactions.Add(transaction);

        // one chat per transaction: reuse the pre-accept chat if they already talked
        var chat = await db.Conversations.FirstOrDefaultAsync(c =>
            c.DeletedAt == null && c.TransactionId == null && c.ExpiresAt > now &&
            ((c.StudentId == userId && c.TutorId == application.ApplicantId) ||
             (c.StudentId == application.ApplicantId && c.TutorId == userId)));

        if (chat != null)
        {
            chat.StudentId = userId;                    // the request's author is the student
            chat.TutorId = application.ApplicantId;
            chat.Transaction = transaction;             // now it lasts until the session ends (+7 days)
        }
        else
        {
            db.Conversations.Add(new Conversation
            {
                StudentId = userId,
                TutorId = application.ApplicantId,
                Transaction = transaction
            });
        }

        var others = request.Applications
            .Where(a => a.Id != applicationId && a.Status == ApplicationStatus.Pending).ToList();

        application.Status = ApplicationStatus.Accepted;
        foreach (var other in request.Applications.Where(a => a.Id != applicationId
                                                           && a.Status == ApplicationStatus.Pending))
            other.Status = ApplicationStatus.Denied;

        request.Status = RequestStatus.Matched;

        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            // e.g. two clicks at once hit the "one transaction per request" unique index
            return Back(requestId, "This request was already matched.", error: true);
        }

        await notifications.NotifyAsync(application.ApplicantId, NotificationType.ApplicationResult,
            $"You were accepted for \"{request.Title}\"" +
                (downPayment > 0 ? $". An upfront payment of ₱{downPayment:0.##} is pending." : ""),
            Url.Action("Details", "Transactions", new { id = transaction.Id })!);
        foreach (var other in others)
            await NotifyDeniedAsync(other.ApplicantId, request);

        TempData["Success"] = "Tutor accepted. A receipt was created.";
        return RedirectToAction("Details", "Transactions", new { id = transaction.Id });
    }

    private Task NotifyDeniedAsync(string tutorId, TutoringRequest request) =>
        notifications.NotifyAsync(tutorId, NotificationType.ApplicationResult,
            $"Your application for \"{request.Title}\" was not accepted",
            Url.Action("Details", "BrowseRequests", new { id = request.Id })!);

    private IActionResult Back(long requestId, string message, bool error = false)
    {
        TempData[error ? "Error" : "Success"] = message;
        return RedirectToAction(nameof(Details), new { id = requestId });
    }
}