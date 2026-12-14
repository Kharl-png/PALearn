using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PALearn.Data;
using PALearn.Models;
using PALearn.Models.ViewModels;

namespace PALearn.Controllers;

[Authorize]
public class DashboardController(
    UserManager<ApplicationUser> userManager,
    ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var user = await userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        if (User.IsInRole(Roles.Admin))
            return RedirectToAction("Index", "AdminDashboard");

        var userId = user.Id;
        var hour = DateTime.UtcNow.AddHours(8).Hour;   // Philippine time
        var greeting = hour < 12 ? "Good morning" : hour < 18 ? "Good afternoon" : "Good evening";

        // Sessions where this user is the student OR the tutor
        var mine = db.TutoringTransactions
            .Where(t => t.StudentId == userId || t.TutorId == userId);

        var counts = await mine
            .GroupBy(t => t.Status)
            .Select(g => new { g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Key, x => x.Count);

        var activeSessions = await mine
            .Where(t => t.Status == TransactionStatus.Ongoing)
            .Include(t => t.Request)
            .Include(t => t.Student)
            .Include(t => t.Tutor)
            .OrderByDescending(t => t.AcceptedAt)
            .Take(3)
            .ToListAsync();

        var openRequests = await db.TutoringRequests
            .Include(r => r.Subjects).ThenInclude(s => s.Subject)
            .Include(r => r.Applications)
            .Where(r => r.AuthorId == userId && r.Status == RequestStatus.Open && !r.IsArchived)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

        var vm = new DashboardViewModel
        {
            Greeting = greeting,
            UserName = user.UserName ?? "",
            FullName = user.FullName,
            Avatar = user.AvatarKey,
            ClassLine = $"{user.Course} {user.YearLevel}-{user.Section}".Trim(),
            IsTutor = User.IsInRole(Roles.Tutor),

            ActiveSessions = counts.GetValueOrDefault(TransactionStatus.Ongoing),
            Completed = counts.GetValueOrDefault(TransactionStatus.Completed),
            Incomplete = counts.GetValueOrDefault(TransactionStatus.Incomplete),
            OpenRequests = openRequests.Count,

            ActiveSessionItems = activeSessions.Select(t =>
            {
                var iAmStudent = t.StudentId == userId;
                return new DashboardSessionItem
                {
                    Id = t.Id,
                    Title = t.Request.Title,
                    OtherName = (iAmStudent ? t.Tutor.UserName : t.Student.UserName) ?? "",
                    OtherRole = iAmStudent ? "Tutor" : "Student",
                    Fee = t.Fee,
                    Paid = t.TotalPaid
                };
            }).ToList(),

            OpenRequestItems = openRequests.Take(5).Select(r => new DashboardRequestItem
            {
                Id = r.Id,
                Title = r.Title,
                SubjectName = string.Join(", ", r.Subjects.Select(s => s.Subject.Name)),
                Budget = r.Budget,
                Age = AgeText(r.CreatedAt),
                ApplicantCount = r.Applications.Count(a => a.Status == ApplicationStatus.Pending)
            }).ToList()
        };

        return View(vm);
    }

    private static string AgeText(DateTime utc)
    {
        var span = DateTime.UtcNow - utc;
        if (span.TotalMinutes < 1) return "just now";
        if (span.TotalHours < 1) return $"{(int)span.TotalMinutes}m ago";
        if (span.TotalDays < 1) return $"{(int)span.TotalHours}h ago";
        return $"{(int)span.TotalDays}d ago";
    }
}