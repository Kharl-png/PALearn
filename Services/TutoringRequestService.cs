using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PALearn.Data;
using PALearn.Infrastructures;
using PALearn.Models;
using PALearn.Models.ViewModels;

namespace PALearn.Services;

public interface ITutoringRequestService
{
    Task<RequestListViewModel> GetListAsync(string userId, bool showArchived);
    Task<(ServiceResult Result, RequestFormViewModel? Form)> GetEditFormAsync(long id, string userId);
    Task LoadSubjectsAsync(RequestFormViewModel form, string? currentSubjectId);
    Task<bool> IsSubjectAllowedAsync(string subjectId, string? currentSubjectId);
    Task CreateAsync(RequestFormViewModel form, string userId);
    Task<ServiceResult> UpdateAsync(long id, RequestFormViewModel form, string userId);
    Task<ServiceResult> DeleteAsync(long id, string userId);
}

public class TutoringRequestService(ApplicationDbContext db) : ITutoringRequestService
{
    public async Task<RequestListViewModel> GetListAsync(string userId, bool showArchived)
    {
        var requests = await db.TutoringRequests
            .Include(r => r.Subjects).ThenInclude(s => s.Subject)
            .Include(r => r.Applications)
            .Where(r => r.AuthorId == userId && r.IsArchived == showArchived)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

        return new RequestListViewModel
        {
            ShowArchived = showArchived,
            Requests = requests.Select(r => new RequestListItemViewModel
            {
                Id = r.Id,
                Title = r.Title,
                SubjectNames = string.Join(", ", r.Subjects.Select(s => s.Subject.Name)),
                CreatedAt = r.CreatedAt,
                Budget = r.Budget,
                Status = r.Status,
                ApplicantCount = r.Applications.Count,
                HasPendingApplications = r.Applications.Any(a => a.Status == ApplicationStatus.Pending),
                CanEdit = RequestRules.CanEdit(r),
                CanDelete = RequestRules.CanDelete(r)
            }).ToList()
        };
    }

    public async Task<(ServiceResult Result, RequestFormViewModel? Form)> GetEditFormAsync(long id, string userId)
    {
        var request = await FindOwnAsync(id, userId);
        if (request == null) return (ServiceResult.NotFound(), null);
        if (RequestRules.EditBlocker(request) is { } blocker) return (ServiceResult.Fail(blocker), null);

        return (ServiceResult.Ok(), new RequestFormViewModel
        {
            Id = request.Id,
            SubjectId = request.Subjects.FirstOrDefault()?.SubjectId,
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
        });
    }

    // Active subjects only, plus the request's current subject even if it was hidden since
    public async Task LoadSubjectsAsync(RequestFormViewModel form, string? currentSubjectId)
    {
        form.Subjects = await db.Subjects
            .Where(s => s.IsActive || s.Id == currentSubjectId)
            .OrderBy(s => s.Category).ThenBy(s => s.Name)
            .Select(s => new SelectListItem($"{s.Name} ({s.Id})", s.Id))
            .ToListAsync();
    }

    public Task<bool> IsSubjectAllowedAsync(string subjectId, string? currentSubjectId) =>
        db.Subjects.AnyAsync(s => s.Id == subjectId && (s.IsActive || s.Id == currentSubjectId));

    public async Task CreateAsync(RequestFormViewModel form, string userId)
    {
        var request = new TutoringRequest { AuthorId = userId };
        CopyFields(form, request);
        request.Subjects.Add(new RequestSubject { SubjectId = form.SubjectId! });

        db.TutoringRequests.Add(request);
        await db.SaveChangesAsync();
    }

    public async Task<ServiceResult> UpdateAsync(long id, RequestFormViewModel form, string userId)
    {
        var request = await FindOwnAsync(id, userId);
        if (request == null) return ServiceResult.NotFound();
        if (RequestRules.EditBlocker(request) is { } blocker) return ServiceResult.Fail(blocker);

        CopyFields(form, request);

        // Swap the subject only if it changed (RequestSubject's key includes the subject)
        if (request.Subjects.FirstOrDefault()?.SubjectId != form.SubjectId)
        {
            foreach (var old in request.Subjects.ToList())
                db.RequestSubjects.Remove(old);
            db.RequestSubjects.Add(new RequestSubject { RequestId = request.Id, SubjectId = form.SubjectId! });
        }

        await db.SaveChangesAsync();
        return ServiceResult.Ok();
    }

    // Soft delete: cancels the request and moves it to the archive
    public async Task<ServiceResult> DeleteAsync(long id, string userId)
    {
        var request = await FindOwnAsync(id, userId);
        if (request == null) return ServiceResult.NotFound();
        if (!RequestRules.CanDelete(request))
            return ServiceResult.Fail("A matched request can't be deleted.");

        request.Status = RequestStatus.Cancelled;
        request.IsArchived = true;

        foreach (var application in request.Applications.Where(a => a.Status == ApplicationStatus.Pending))
            application.Status = ApplicationStatus.Denied;

        await db.SaveChangesAsync();
        return ServiceResult.Ok();
    }

    // Always filters by owner, so changing the id in the URL can't reach someone else's request
    private Task<TutoringRequest?> FindOwnAsync(long id, string userId) =>
        db.TutoringRequests
            .Include(r => r.Subjects)
            .Include(r => r.Applications)
            .FirstOrDefaultAsync(r => r.Id == id && r.AuthorId == userId);

    private static void CopyFields(RequestFormViewModel form, TutoringRequest request)
    {
        request.Title = form.Title.Trim();
        request.Description = form.Description?.Trim();
        request.DurationValue = form.DurationValue;
        request.DurationUnit = form.DurationUnit;
        request.Modality = form.Modality;
        // Online requests are always "Within PUP", even if the browser script was bypassed
        request.Location = form.Modality == Modality.Online ? LocationType.WithinPUP : form.Location;
        request.Budget = form.Budget;
        request.StruggleLevel = form.StruggleLevel;
        request.ScheduleDaysMask = ScheduleConflicts.ToMask(form.ScheduleDays);
        request.ScheduleStart = form.ScheduleStart;
        request.ScheduleEnd = form.ScheduleEnd;
    }
}