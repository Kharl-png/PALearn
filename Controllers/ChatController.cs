using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PALearn.Data;
using PALearn.Infrastructures;
using PALearn.Models;
using PALearn.Services;
using PALearn.Models.ViewModels;

namespace PALearn.Controllers;

[Authorize(Roles = Roles.Student)]   // tutors keep the Student role too
public class ChatController(
    ApplicationDbContext db,
    NotificationService notifications,
    UserManager<ApplicationUser> userManager) : Controller
{
    // INBOX
    public async Task<IActionResult> Index()
    {
        var me = userManager.GetUserId(User)!;
        var now = DateTime.UtcNow;

        var chats = await db.Conversations
            .Include(c => c.Student).Include(c => c.Tutor)
            .Include(c => c.Transaction).ThenInclude(t => t!.Request)
            .Include(c => c.Messages.OrderByDescending(m => m.SentAt).Take(1))   // only the latest message
            .Where(c => (c.StudentId == me || c.TutorId == me) && c.DeletedAt == null)
            .ToListAsync();

        var items = chats
            .Where(c => !ChatRules.IsClosed(c, now))
            .Select(c => new ChatListItem
            {
                ConversationId = c.Id,
                Other = c.StudentId == me ? c.Tutor : c.Student,
                Subtitle = c.Transaction != null ? "Session · " + c.Transaction.Request.Title : "No session yet",
                LastMessage = c.Messages.FirstOrDefault()?.Content,
                SortDate = c.Messages.FirstOrDefault()?.SentAt ?? c.CreatedAt,
                ExpiryNote = ChatRules.Describe(c, now)
            })
            .OrderByDescending(i => i.SortDate)
            .ToList();

        return View(items);
    }

    // START (or reuse) a chat with someone. Used by every "Chat" button.
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Start(string username)
    {
        var meUser = await userManager.GetUserAsync(User);
        if (meUser == null) return Challenge();
        if (!meUser.IsVerified) return Fail("Your account must be verified before you can chat.");

        var other = await userManager.FindByNameAsync(username ?? "");
        if (other == null) return NotFound();
        if (other.Id == meUser.Id) return Fail("You can't chat with yourself.");
        if (!other.IsVerified) return Fail("You can only chat with verified users.");

        var now = DateTime.UtcNow;
        var existing = (await db.Conversations
            .Include(c => c.Transaction)
            .Where(c => c.DeletedAt == null &&
                ((c.StudentId == meUser.Id && c.TutorId == other.Id) ||
                 (c.StudentId == other.Id && c.TutorId == meUser.Id)))
            .ToListAsync())
            .FirstOrDefault(c => !ChatRules.IsClosed(c, now));

        if (existing != null) return RedirectToAction(nameof(Open), new { id = existing.Id });

        var chat = new Conversation { StudentId = meUser.Id, TutorId = other.Id };   // ExpiresAt = now + 7 days (model default)
        db.Conversations.Add(chat);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Open), new { id = chat.Id });
    }

    // CHAT PAGE
    public async Task<IActionResult> Open(long id)
    {
        var me = userManager.GetUserId(User)!;
        var chat = await LoadAsync(id, me);
        if (chat == null) return NotFound();   // not yours, or doesn't exist

        // opening the chat clears its message notification
        var url = Url.Action(nameof(Open), "Chat", new { id });
        await db.Notifications
            .Where(n => n.UserId == me && n.Url == url && !n.IsRead)
            .ExecuteUpdateAsync(s => s.SetProperty(n => n.IsRead, true));

        var now = DateTime.UtcNow;
        var messages = await db.Messages
            .Where(m => m.ConversationId == id)
            .OrderByDescending(m => m.SentAt).Take(200)   // latest 200, shown oldest first
            .OrderBy(m => m.SentAt)
            .ToListAsync();

        var vm = new ChatOpenViewModel
        {
            Id = chat.Id,
            MyId = me,
            Other = chat.StudentId == me ? chat.Tutor : chat.Student,
            Subtitle = chat.Transaction != null ? "Session · " + chat.Transaction.Request.Title : "No session yet",
            ExpiryNote = ChatRules.Describe(chat, now),
            IsClosed = ChatRules.IsClosed(chat, now),
            TransactionId = chat.TransactionId,
            Messages = messages
        };
        return View(vm);
    }

    // SEND
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Send(long id, string? content)
    {
        var me = userManager.GetUserId(User)!;
        var chat = await LoadAsync(id, me);
        if (chat == null) return NotFound();

        if (ChatRules.IsClosed(chat, DateTime.UtcNow))
            return Back(id, "This chat has expired.");

        content = content?.Trim();
        if (string.IsNullOrEmpty(content)) return Back(id, "Please type a message.");
        if (content.Length > 2000) return Back(id, "A message cannot exceed 2000 characters.");

        db.Messages.Add(new Message { ConversationId = id, SenderId = me, Content = content });
        await db.SaveChangesAsync();

        var iAmStudent = chat.StudentId == me;
        var sender = iAmStudent ? chat.Student : chat.Tutor;
        await notifications.NotifyAsync(iAmStudent ? chat.TutorId : chat.StudentId,
            NotificationType.Message, $"{sender.FullName}: {content}",
            Url.Action(nameof(Open), "Chat", new { id })!);
        return RedirectToAction(nameof(Open), new { id });
    }

    // ---------- helpers ----------

    // Only the two people in the chat can load it
    private Task<Conversation?> LoadAsync(long id, string me) =>
        db.Conversations
            .Include(c => c.Student).Include(c => c.Tutor)
            .Include(c => c.Transaction).ThenInclude(t => t!.Request)
            .FirstOrDefaultAsync(c => c.Id == id && (c.StudentId == me || c.TutorId == me));

    private IActionResult Back(long id, string error)
    {
        TempData["Error"] = error;
        return RedirectToAction(nameof(Open), new { id });
    }

    private IActionResult Fail(string error)
    {
        TempData["Error"] = error;
        return RedirectToAction(nameof(Index));
    }
}