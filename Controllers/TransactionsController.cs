using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PALearn.Data;
using PALearn.Models;
using PALearn.Services;

namespace PALearn.Controllers;

[Authorize(Roles = Roles.Student)]   // tutors keep the Student role too
public class TransactionsController(
    ApplicationDbContext db,
    NotificationService notifications,
    UserManager<ApplicationUser> userManager) : Controller
{
    // SESSIONS LIST
    public async Task<IActionResult> Index()
    {
        var userId = userManager.GetUserId(User)!;

        var sessions = await db.TutoringTransactions
            .Include(t => t.Request)
            .Include(t => t.Student)
            .Include(t => t.Tutor)
            .Where(t => t.StudentId == userId || t.TutorId == userId)
            .OrderByDescending(t => t.AcceptedAt)
            .ToListAsync();

        ViewData["UserId"] = userId;
        return View(sessions);
    }

    // SESSION / RECEIPT PAGE
    public async Task<IActionResult> Details(long id)
    {
        var t = await LoadAsync(id);
        if (t == null) return NotFound();   // not yours, or doesn't exist

        ViewData["IsStudent"] = t.StudentId == userManager.GetUserId(User);
        return View(t);
    }

    // STUDENT: add method/reference to the pending upfront payment
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpfrontDetails(long id, string? method, string? reference)
    {
        var t = await LoadAsync(id);
        if (t == null || t.StudentId != userManager.GetUserId(User)) return NotFound();

        var upfront = t.Payments.FirstOrDefault(p => p.Type == PaymentType.Upfront && !p.IsConfirmed);
        if (upfront == null || t.Status != TransactionStatus.Ongoing)
            return Back(id, "There is no pending upfront payment.", true);

        var (error, m, r) = CheckFields(method, reference);
        if (error != null) return Back(id, error, true);

        upfront.Method = m;
        upfront.Reference = r;
        await db.SaveChangesAsync();
        await NotifySessionAsync(t.TutorId, NotificationType.Payment,
            $"{t.Student.FullName} sent upfront payment details. Please confirm.", id);
        return Back(id, "Upfront payment details saved. Waiting for the tutor to confirm.");
    }

    // STUDENT: record a balance payment
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> RecordPayment(long id, decimal amount, string? method, string? reference)
    {
        var t = await LoadAsync(id);
        if (t == null || t.StudentId != userManager.GetUserId(User)) return NotFound();

        if (t.Status != TransactionStatus.Ongoing || t.StartedAt == null)
            return Back(id, "Balance payments can only be recorded while the session is ongoing.", true);

        var (error, m, r) = CheckFields(method, reference);
        if (error != null) return Back(id, error, true);

        amount = Math.Round(amount, 2);
        var toRecord = t.Fee - t.Payments.Sum(p => p.Amount);   // includes pending ones
        if (toRecord <= 0)
            return Back(id, "The full fee has already been recorded.", true);
        if (amount <= 0 || amount > toRecord)
            return Back(id, $"The amount must be between ₱0.01 and ₱{toRecord:0.##}.", true);

        t.Payments.Add(new TransactionPayment
        {
            Type = PaymentType.Balance,
            Amount = amount,
            Method = m,
            Reference = r,
            RecordedById = t.StudentId
        });
        await db.SaveChangesAsync();
        await NotifySessionAsync(t.TutorId, NotificationType.Payment,
            $"{t.Student.FullName} recorded a ₱{amount:0.##} payment. Please confirm.", id);
        return Back(id, "Payment recorded. The tutor needs to confirm it.");
    }

    // TUTOR: confirm a payment. Here "id" is the PAYMENT id.
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ConfirmPayment(long id)
    {
        var userId = userManager.GetUserId(User)!;

        var payment = await db.TransactionPayments.FirstOrDefaultAsync(p => p.Id == id);
        if (payment == null) return NotFound();

        var t = await db.TutoringTransactions
            .Include(x => x.Payments)
            .FirstOrDefaultAsync(x => x.Id == payment.TransactionId && x.TutorId == userId);
        if (t == null) return NotFound();

        if (t.Status != TransactionStatus.Ongoing)
            return Back(t.Id, "This session is already closed.", true);

        var p = t.Payments.First(x => x.Id == id);
        if (p.IsConfirmed) return Back(t.Id, "This payment is already confirmed.", true);

        var now = DateTime.UtcNow;
        p.IsConfirmed = true;
        p.ConfirmedAt = now;
        t.TotalPaid = t.Payments.Where(x => x.IsConfirmed).Sum(x => x.Amount);

        var message = "Payment confirmed.";
        if (p.Type == PaymentType.Upfront && t.StartedAt == null)
        {
            t.StartedAt = now;
            message = "Upfront payment confirmed. The session has started.";
        }

        // the two may have already agreed on an outcome while the fee was unpaid
        if (TryClose(t)) message += $" Both of you agreed, so the session is now {t.Status}.";

        await db.SaveChangesAsync();
        await NotifySessionAsync(t.StudentId, NotificationType.Payment,
            $"Your tutor confirmed your ₱{p.Amount:0.##} payment" +
                (t.Status == TransactionStatus.Ongoing ? "" : $". The session is now {t.Status}."), t.Id);
        return Back(t.Id, message);
    }

    // BOTH: say how the session went (Completed / Incomplete)
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Outcome(long id, CloseOutcome? outcome, string? reason)
    {
        var t = await LoadAsync(id);
        if (t == null) return NotFound();

        if (t.Status != TransactionStatus.Ongoing || t.StartedAt == null)
            return Back(id, "This session can't be closed right now.", true);
        if (outcome == null)
            return Back(id, "Please choose Completed or Incomplete.", true);

        reason = reason?.Trim();
        if (outcome == CloseOutcome.Incomplete && string.IsNullOrEmpty(reason))
            return Back(id, "Please give a reason when the session is incomplete.", true);
        if (reason?.Length > 500)
            return Back(id, "The reason cannot exceed 500 characters.", true);
        if (outcome == CloseOutcome.Completed) reason = null;

        if (t.StudentId == userManager.GetUserId(User))
        {
            t.StudentOutcome = outcome;
            t.StudentReason = reason;
        }
        else
        {
            t.TutorOutcome = outcome;
            t.TutorReason = reason;
        }

        string message;
        if (TryClose(t))
        {
            message = $"Both of you agreed. The session is now {t.Status}.";
        }
        else if (t.StudentOutcome == null || t.TutorOutcome == null)
        {
            message = "Your answer was saved. Waiting for the other person to answer.";
        }
        else if (t.StudentOutcome != t.TutorOutcome)
        {
            message = "Your answers don't match yet. The session stays open until you agree.";
        }
        else
        {
            message = $"You agree, but the full fee must be confirmed first (₱{t.Fee - t.TotalPaid:0.##} remaining).";
        }

        await db.SaveChangesAsync();
        var iAmStudent = t.StudentId == userManager.GetUserId(User);
        var myName = iAmStudent ? t.Student.FullName : t.Tutor.FullName;
        await NotifySessionAsync(iAmStudent ? t.TutorId : t.StudentId, NotificationType.Completion,
            t.Status == TransactionStatus.Ongoing
                ? $"{myName} marked \"{t.Request.Title}\" as {outcome}"
                : $"\"{t.Request.Title}\" is now {t.Status}", id);
        return Back(id, message);
    }

    // STUDENT: rate the tutor (once, after the session is closed)
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Rate(long id, byte rating, string? comment)
    {
        var t = await LoadAsync(id);
        if (t == null || t.StudentId != userManager.GetUserId(User)) return NotFound();

        if (t.Status == TransactionStatus.Ongoing)
            return Back(id, "You can rate the tutor after the session is closed.", true);
        if (t.TutorRating != null)
            return Back(id, "You already rated this tutor.", true);
        if (rating < 1 || rating > 5)
            return Back(id, "Please choose a rating from 1 to 5.", true);

        comment = comment?.Trim();
        if (comment?.Length > 500)
            return Back(id, "The comment cannot exceed 500 characters.", true);

        t.TutorRating = rating;
        t.RatingComment = string.IsNullOrEmpty(comment) ? null : comment;
        await db.SaveChangesAsync();
        return Back(id, "Thanks! Your rating was saved.");
    }

    // ---------- helpers ----------

    // Only the student or the tutor of a session can load it
    private async Task<TutoringTransaction?> LoadAsync(long id)
    {
        var userId = userManager.GetUserId(User);
        return await db.TutoringTransactions
            .Include(t => t.Request).ThenInclude(r => r.Subjects).ThenInclude(s => s.Subject)
            .Include(t => t.Student)
            .Include(t => t.Tutor)
            .Include(t => t.Payments)
            .FirstOrDefaultAsync(t => t.Id == id && (t.StudentId == userId || t.TutorId == userId));
    }

    private Task NotifySessionAsync(string userId, NotificationType type, string text, long sessionId) =>
        notifications.NotifyAsync(userId, type, text,
            Url.Action(nameof(Details), "Transactions", new { id = sessionId })!);

    // Closes the session if both answers match AND the full fee is confirmed
    private static bool TryClose(TutoringTransaction t)
    {
        if (t.Status != TransactionStatus.Ongoing || t.StartedAt == null) return false;
        if (t.StudentOutcome == null || t.TutorOutcome == null) return false;
        if (t.StudentOutcome != t.TutorOutcome) return false;
        if (t.TotalPaid < t.Fee) return false;

        t.Status = t.StudentOutcome == CloseOutcome.Completed
            ? TransactionStatus.Completed
            : TransactionStatus.Incomplete;
        t.EndedAt = DateTime.UtcNow;

        if (t.Status == TransactionStatus.Incomplete)
        {
            var text = $"Student: {t.StudentReason} | Tutor: {t.TutorReason}";
            t.EndReason = text.Length > 500 ? text[..500] : text;
        }
        return true;
    }

    private static (string? Error, string Method, string? Reference) CheckFields(string? method, string? reference)
    {
        method = method?.Trim();
        reference = reference?.Trim();
        if (string.IsNullOrEmpty(method))
            return ("Please enter the payment method (for example GCash).", "", null);
        if (method.Length > 50)
            return ("The method cannot exceed 50 characters.", "", null);
        if (reference?.Length > 100)
            return ("The reference number cannot exceed 100 characters.", "", null);
        return (null, method, string.IsNullOrEmpty(reference) ? null : reference);
    }

    private IActionResult Back(long id, string message, bool error = false)
    {
        TempData[error ? "Error" : "Success"] = message;
        return RedirectToAction(nameof(Details), new { id });
    }
}