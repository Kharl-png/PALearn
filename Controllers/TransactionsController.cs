using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PALearn.Data;
using PALearn.Infrastructures;
using PALearn.Models;
using PALearn.Services;

namespace PALearn.Controllers;

[Authorize(Roles = Roles.Student)]   // tutors keep the Student role too
public class TransactionsController(
    ApplicationDbContext db,
    NotificationService notifications,
    UserManager<ApplicationUser> userManager,
    IWebHostEnvironment env) : Controller
{
    private const long UploadLimit = 12 * 1024 * 1024;
    private static readonly string[] Methods = ["GCash", "Maya", "Bank transfer", "Cash", "Other"];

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
        ViewData["Materials"] = await db.SessionMaterials
            .Where(m => m.TransactionId == id)
            .OrderByDescending(m => m.UploadedAt)
            .ToListAsync();
        return View(t);
    }

    // STUDENT: send proof for an existing pending payment (mainly the upfront). "id" is the PAYMENT id.
    [HttpPost, ValidateAntiForgeryToken]
    [RequestSizeLimit(UploadLimit)]
    public async Task<IActionResult> SubmitProof(long id, string? method, string? reference, IFormFile? proof)
    {
        var (t, p) = await LoadPaymentAsync(id);
        if (t == null || p == null || t.StudentId != userManager.GetUserId(User)) return NotFound();

        if (t.Status != TransactionStatus.Ongoing || !p.NeedsProof)
            return Back(t.Id, "This payment doesn't need proof right now.", true);

        var (error, m, r) = CheckFields(method, reference);
        error ??= TransactionFiles.ValidateProof(proof);
        if (error != null) return Back(t.Id, error, true);

        var oldProof = p.ProofPath;
        p.ProofPath = await TransactionFiles.SaveAsync(env, "payments", t.Id, proof!);
        p.Method = m;
        p.Reference = r;
        p.RejectedAt = null;
        p.RejectionReason = null;
        await db.SaveChangesAsync();
        TransactionFiles.Delete(env, oldProof);

        await NotifySessionAsync(t.TutorId, NotificationType.Payment,
            $"{t.Student.FullName} sent proof of payment. Please verify.", t.Id);
        return Back(t.Id, "Proof of payment sent. Waiting for the tutor to verify it.");
    }

    // STUDENT: record a balance payment with proof
    [HttpPost, ValidateAntiForgeryToken]
    [RequestSizeLimit(UploadLimit)]
    public async Task<IActionResult> RecordPayment(long id, decimal amount, string? method, string? reference, IFormFile? proof)
    {
        var t = await LoadAsync(id);
        if (t == null || t.StudentId != userManager.GetUserId(User)) return NotFound();

        if (t.Status != TransactionStatus.Ongoing || t.StartedAt == null)
            return Back(id, "Balance payments can only be recorded while the session is ongoing.", true);

        var (error, m, r) = CheckFields(method, reference);
        error ??= TransactionFiles.ValidateProof(proof);
        if (error != null) return Back(id, error, true);

        amount = Math.Round(amount, 2);
        var toRecord = t.Fee - t.Payments.Where(p => p.CountsTowardFee).Sum(p => p.Amount);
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
            ProofPath = await TransactionFiles.SaveAsync(env, "payments", t.Id, proof!),
            RecordedById = t.StudentId
        });
        await db.SaveChangesAsync();
        await NotifySessionAsync(t.TutorId, NotificationType.Payment,
            $"{t.Student.FullName} sent a ₱{amount:0.##} payment. Please verify.", id);
        return Back(id, "Payment sent. It will be recorded once the tutor verifies it.");
    }

    // TUTOR: verify a payment. Here "id" is the PAYMENT id.
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ConfirmPayment(long id)
    {
        var (t, p) = await LoadPaymentAsync(id);
        if (t == null || p == null || t.TutorId != userManager.GetUserId(User)) return NotFound();

        if (t.Status != TransactionStatus.Ongoing)
            return Back(t.Id, "This session is already closed.", true);
        if (p.IsConfirmed) return Back(t.Id, "This payment is already confirmed.", true);
        if (p.Amount > 0 && !p.AwaitingVerification)
            return Back(t.Id, "The student hasn't sent proof for this payment yet.", true);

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

    // TUTOR: reject a proof. Here "id" is the PAYMENT id.
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> RejectPayment(long id, string? reason)
    {
        var (t, p) = await LoadPaymentAsync(id);
        if (t == null || p == null || t.TutorId != userManager.GetUserId(User)) return NotFound();

        if (t.Status != TransactionStatus.Ongoing || !p.AwaitingVerification)
            return Back(t.Id, "This payment can't be rejected right now.", true);

        reason = reason?.Trim();
        if (string.IsNullOrEmpty(reason))
            return Back(t.Id, "Please say why you're rejecting this payment.", true);
        if (reason.Length > 300)
            return Back(t.Id, "The reason cannot exceed 300 characters.", true);

        p.RejectedAt = DateTime.UtcNow;
        p.RejectionReason = reason;
        var closed = TryClose(t);   // this may have been the only thing keeping the session open
        await db.SaveChangesAsync();
        await NotifySessionAsync(t.StudentId, NotificationType.Payment,
            $"Your tutor rejected your ₱{p.Amount:0.##} payment: {reason}" +
                (closed ? $". The session is now {t.Status}." : ""), t.Id);
        return Back(t.Id, "Payment rejected. The student was notified." +
            (closed ? $" The session is now {t.Status}." : ""));
    }

    // Proof image, only for the two people in the session. "id" is the PAYMENT id.
    public async Task<IActionResult> Proof(long id)
    {
        var (t, p) = await LoadPaymentAsync(id);
        if (t == null || p?.ProofPath == null) return NotFound();

        Response.Headers["X-Content-Type-Options"] = "nosniff";
        return PrivateFiles.Serve(this, env, p.ProofPath);
    }

    // TUTOR: share a learning material
    [HttpPost, ValidateAntiForgeryToken]
    [RequestSizeLimit(UploadLimit)]
    public async Task<IActionResult> UploadMaterial(long id, string? title, string? description, IFormFile? file)
    {
        var t = await LoadAsync(id);
        if (t == null || t.TutorId != userManager.GetUserId(User)) return NotFound();

        if (t.Status != TransactionStatus.Ongoing)
            return Back(id, "You can't add materials to a closed session.", true);

        title = title?.Trim();
        description = description?.Trim();
        if (string.IsNullOrEmpty(title)) return Back(id, "Please give the material a title.", true);
        if (title.Length > 100) return Back(id, "The title cannot exceed 100 characters.", true);
        if (description?.Length > 500) return Back(id, "The description cannot exceed 500 characters.", true);
        if (file == null) return Back(id, "Please choose a file.", true);

        var error = ChatAttachments.Validate(file);   // images, PDF, DOCX, PPTX up to 10 MB
        if (error != null) return Back(id, error, true);

        var name = Path.GetFileName(file.FileName);
        if (name.Length > 200) name = name[..190] + Path.GetExtension(name);

        db.SessionMaterials.Add(new SessionMaterial
        {
            TransactionId = id,
            Title = title,
            Description = string.IsNullOrEmpty(description) ? null : description,
            FileName = name,
            FilePath = await TransactionFiles.SaveAsync(env, "materials", id, file),
            FileSize = file.Length
        });
        await db.SaveChangesAsync();
        await NotifySessionAsync(t.StudentId, NotificationType.Completion,
            $"{t.Tutor.FullName} shared a material: {title}", id);
        return Back(id, "Material shared.");
    }

    // TUTOR: remove a material. "id" is the MATERIAL id.
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteMaterial(long id)
    {
        var userId = userManager.GetUserId(User);
        var m = await db.SessionMaterials.Include(x => x.Transaction)
            .FirstOrDefaultAsync(x => x.Id == id && x.Transaction.TutorId == userId);
        if (m == null) return NotFound();

        if (m.Transaction.Status != TransactionStatus.Ongoing)
            return Back(m.TransactionId, "You can't remove materials from a closed session.", true);

        db.SessionMaterials.Remove(m);
        await db.SaveChangesAsync();
        TransactionFiles.Delete(env, m.FilePath);
        return Back(m.TransactionId, "Material removed.");
    }

    // Download/view a material, only for the two people in the session
    public async Task<IActionResult> Material(long id)
    {
        var userId = userManager.GetUserId(User);
        var m = await db.SessionMaterials.FirstOrDefaultAsync(x => x.Id == id &&
            (x.Transaction.StudentId == userId || x.Transaction.TutorId == userId));
        if (m == null) return NotFound();

        Response.Headers["X-Content-Type-Options"] = "nosniff";
        return PrivateFiles.Serve(this, env, m.FilePath, m.FileName);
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
        else if (t.Payments.Any(p => p.AwaitingVerification))
        {
            message = "You agree, but a payment is still waiting for the tutor to verify or reject it.";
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

    // STUDENT: rate the tutor (once, only after a Completed session)
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Rate(long id, byte rating, string? comment)
    {
        var t = await LoadAsync(id);
        if (t == null || t.StudentId != userManager.GetUserId(User)) return NotFound();

        if (t.Status != TransactionStatus.Completed)
            return Back(id, "You can only rate the tutor after a completed session.", true);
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

    // Finds a payment, but only inside a session that belongs to the current user
    private async Task<(TutoringTransaction?, TransactionPayment?)> LoadPaymentAsync(long paymentId)
    {
        var sessionId = await db.TransactionPayments
            .Where(p => p.Id == paymentId)
            .Select(p => (long?)p.TransactionId)
            .FirstOrDefaultAsync();
        var t = sessionId == null ? null : await LoadAsync(sessionId.Value);
        return (t, t?.Payments.FirstOrDefault(p => p.Id == paymentId));
    }

    private Task NotifySessionAsync(string userId, NotificationType type, string text, long sessionId) =>
        notifications.NotifyAsync(userId, type, text,
            Url.Action(nameof(Details), "Transactions", new { id = sessionId })!);

    // Closes the session if both answers match. Only Completed needs the full fee confirmed.
    private static bool TryClose(TutoringTransaction t)
    {
        if (t.Status != TransactionStatus.Ongoing || t.StartedAt == null) return false;
        if (t.StudentOutcome == null || t.TutorOutcome == null) return false;
        if (t.StudentOutcome != t.TutorOutcome) return false;
        if (t.StudentOutcome == CloseOutcome.Completed && t.TotalPaid < t.Fee) return false;
        if (t.Payments.Any(p => p.AwaitingVerification)) return false;   // verify or reject it first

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
        if (method == null || !Methods.Contains(method))
            return ("Please choose a payment method.", "", null);
        if (string.IsNullOrEmpty(reference) && method != "Cash")
            return ("Please enter the reference number.", "", null);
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