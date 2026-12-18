using Microsoft.EntityFrameworkCore;
using PALearn.Data;
using PALearn.Infrastructures;
using PALearn.Models;
using PALearn.Models.ViewModels;

namespace PALearn.Services;

public interface ITutorApplicantService
{
    Task<RequestDetailsViewModel?> GetDetailsAsync(long requestId, string userId);
    Task<ServiceResult> DeclineAsync(long requestId, long applicationId, string userId);
    Task<ServiceResult> AcceptAsync(AcceptApplicantViewModel form, string userId);
}

public class TutorApplicantService(
    ApplicationDbContext db,
    IScheduleConflictService conflictService,
    ILogger<TutorApplicantService> logger) : ITutorApplicantService
{
    public async Task<RequestDetailsViewModel?> GetDetailsAsync(long requestId, string userId)
    {
        var request = await db.TutoringRequests
            .Include(r => r.Subjects).ThenInclude(s => s.Subject)
            .Include(r => r.Applications.OrderBy(a => a.CreatedAt))
                .ThenInclude(a => a.Applicant)
            .FirstOrDefaultAsync(r => r.Id == requestId && r.AuthorId == userId);
        if (request == null) return null;

        var applicantIds = request.Applications.Select(a => a.ApplicantId).Distinct().ToList();
        var conflicting = await conflictService.GetConflictingTutorIdsAsync(request, applicantIds);

        // applicants' weekly hours (one small query for all applicants at once)
        var slotsByUser = (await db.TutorAvailabilities
                .Where(s => applicantIds.Contains(s.UserId))
                .ToListAsync())
            .GroupBy(s => s.UserId)
            .ToDictionary(g => g.Key, g => g.ToList());

        return new RequestDetailsViewModel
        {
            Id = request.Id,
            Title = request.Title,
            Description = request.Description,
            SubjectNames = string.Join(", ", request.Subjects.Select(s => s.Subject.Name)),
            Status = request.Status,
            IsArchived = request.IsArchived,
            Budget = request.Budget,
            DurationValue = request.DurationValue,
            DurationUnit = request.DurationUnit,
            ScheduleText = request.ScheduleDaysMask == 0
                ? "Flexible / to be agreed"
                : ScheduleConflicts.Format(request.ScheduleDaysMask, request.ScheduleStart, request.ScheduleEnd),
            Modality = request.Modality,
            Location = request.Location,
            StruggleLevel = request.StruggleLevel,
            CreatedAt = request.CreatedAt,
            CanEdit = RequestRules.CanEdit(request),
            CanDelete = RequestRules.CanDelete(request) && !request.IsArchived,
            Applicants = request.Applications.Select(a =>
            {
                slotsByUser.TryGetValue(a.ApplicantId, out var slots);
                slots ??= [];

                return new ApplicantViewModel
                {
                    ApplicationId = a.Id,
                    UserName = a.Applicant.UserName ?? string.Empty,
                    FullName = a.Applicant.FullName,
                    AvatarKey = a.Applicant.AvatarKey,
                    YearLevel = a.Applicant.YearLevel,
                    AppliedAt = a.CreatedAt,
                    Message = a.Message,
                    Status = a.Status,
                    HasScheduleConflict = conflicting.Contains(a.ApplicantId),
                    CanDecide = request.Status == RequestStatus.Open && a.Status == ApplicationStatus.Pending,
                    Availability = AvailabilityHelper.ToLines(slots),
                    ScheduleFit = AvailabilityHelper.CheckFit(
                        request.ScheduleDaysMask, request.ScheduleStart, request.ScheduleEnd, slots),
                    AcceptForm = new AcceptApplicantViewModel
                    {
                        RequestId = request.Id,
                        ApplicationId = a.Id,
                        Fee = request.Budget,
                        DownPayment = Math.Round(request.Budget / 2, 2)
                    }
                };
            }).ToList()
        };
    }

    public async Task<ServiceResult> DeclineAsync(long requestId, long applicationId, string userId)
    {
        var application = await db.TutorApplications
            .Include(a => a.Request)
            .FirstOrDefaultAsync(a => a.Id == applicationId
                                   && a.RequestId == requestId
                                   && a.Request.AuthorId == userId);
        if (application == null) return ServiceResult.NotFound();

        if (application.Request.Status != RequestStatus.Open
            || application.Status != ApplicationStatus.Pending)
            return ServiceResult.Fail("This application can no longer be declined.");

        application.Status = ApplicationStatus.Denied;
        await db.SaveChangesAsync();
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> AcceptAsync(AcceptApplicantViewModel form, string userId)
    {
        var request = await db.TutoringRequests
            .Include(r => r.Applications)
            .FirstOrDefaultAsync(r => r.Id == form.RequestId && r.AuthorId == userId);
        var application = request?.Applications.FirstOrDefault(a => a.Id == form.ApplicationId);
        if (request == null || application == null) return ServiceResult.NotFound();

        if (request.Status != RequestStatus.Open || request.IsArchived
            || application.Status != ApplicationStatus.Pending)
            return ServiceResult.Fail("This applicant can no longer be accepted.");

        var fee = Math.Round(form.Fee!.Value, 2);
        var downPayment = Math.Round(form.DownPayment!.Value, 2);
        if (downPayment > fee)
            return ServiceResult.Fail("The upfront payment must be between 0 and the agreed fee.");

        var conflicting = await conflictService.GetConflictingTutorIdsAsync(request, [application.ApplicantId]);
        if (conflicting.Count > 0)
            return ServiceResult.Fail("This tutor has an ongoing session that overlaps with your schedule.");

        var transaction = CreateTransaction(request, application.ApplicantId, fee, downPayment);
        db.TutoringTransactions.Add(transaction);
        await AttachChatAsync(transaction);

        application.Status = ApplicationStatus.Accepted;
        foreach (var other in request.Applications.Where(a => a.Id != application.Id
                                                           && a.Status == ApplicationStatus.Pending))
            other.Status = ApplicationStatus.Denied;

        request.Status = RequestStatus.Matched;

        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            logger.LogError(ex, "Could not accept application {ApplicationId}", application.Id);

            // e.g. two clicks at once hit the "one transaction per request" unique index
            var alreadyMatched = await db.TutoringTransactions.AnyAsync(t => t.RequestId == request.Id);
            return ServiceResult.Fail(alreadyMatched
                ? "This request was already matched."
                : "The tutor couldn't be accepted. Please try again.");
        }

        return ServiceResult.Ok(transaction.Id);
    }

    private static TutoringTransaction CreateTransaction(
        TutoringRequest request, string tutorId, decimal fee, decimal downPayment)
    {
        var now = DateTime.UtcNow;
        var transaction = new TutoringTransaction
        {
            RequestId = request.Id,
            StudentId = request.AuthorId,
            TutorId = tutorId,
            Fee = fee,
            DownPayment = downPayment,
            TotalPaid = 0,                              // only confirmed payments count
            Status = TransactionStatus.Ongoing,
            AcceptedAt = now,
            StartedAt = downPayment == 0 ? now : null   // no upfront needed -> starts now
        };

        if (downPayment > 0)
        {
            transaction.Payments.Add(new TransactionPayment
            {
                Type = PaymentType.Upfront,
                Amount = downPayment,
                Method = "Not specified",
                RecordedById = request.AuthorId,
                IsConfirmed = false
            });
        }

        return transaction;
    }

    // One chat per transaction: reuse the pre-accept chat if they already talked
    private async Task AttachChatAsync(TutoringTransaction transaction)
    {
        var studentId = transaction.StudentId;
        var tutorId = transaction.TutorId;
        var now = DateTime.UtcNow;

        var chat = await db.Conversations.FirstOrDefaultAsync(c =>
            c.DeletedAt == null && c.TransactionId == null && c.ExpiresAt > now &&
            ((c.StudentId == studentId && c.TutorId == tutorId) ||
             (c.StudentId == tutorId && c.TutorId == studentId)));

        if (chat == null)
        {
            chat = new Conversation();
            db.Conversations.Add(chat);
        }

        chat.StudentId = studentId;     // the request's author is the student
        chat.TutorId = tutorId;
        chat.Transaction = transaction; // now it lasts until the session ends (+7 days)
    }
}