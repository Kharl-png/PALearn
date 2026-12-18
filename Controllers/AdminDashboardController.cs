using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PALearn.Data;
using PALearn.Models;
using PALearn.Models.ViewModels;

namespace PALearn.Controllers;

[Authorize(Roles = Roles.Admin)]
public class AdminDashboardController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        // same "banned" rule as the Users page (far-future LockoutEnd, not a 5-minute lockout)
        var banThreshold = DateTimeOffset.UtcNow.AddYears(50);

        var tutorIds = from ur in db.UserRoles
                       join r in db.Roles on ur.RoleId equals r.Id
                       where r.Name == Roles.Tutor
                       select ur.UserId;

        var vm = new AdminDashboardViewModel
        {
            PendingStudentVerifications = await db.VerificationRequests.CountAsync(v =>
                v.Status == VerificationStatus.Pending && v.Type == VerificationType.BasicCredential),

            PendingTutorApplications = await db.VerificationRequests.CountAsync(v =>
                v.Status == VerificationStatus.Pending && v.Type == VerificationType.TutorCredential),

            OpenComplaints = await db.SupportTickets.CountAsync(t => t.Status == TicketStatus.Open),

            // tutors keep the Student role, so "Students" excludes them to avoid double counting
            Students = await (from ur in db.UserRoles
                              join r in db.Roles on ur.RoleId equals r.Id
                              where r.Name == Roles.Student && !tutorIds.Contains(ur.UserId)
                              select ur.UserId).CountAsync(),

            Tutors = await tutorIds.CountAsync(),

            ActiveSessions = await db.TutoringTransactions.CountAsync(t =>
                t.Status == TransactionStatus.Ongoing),

            BannedAccounts = await db.Users.CountAsync(u =>
                u.LockoutEnd != null && u.LockoutEnd > banThreshold)
        };

        return View(vm);
    }
}