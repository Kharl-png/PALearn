
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PALearn.Data;
using PALearn.Models;
using PALearn.Models.ViewModels;

namespace PALearn.Controllers;

[Authorize(Roles = Roles.Student)]
public class TutorDirectoryController(
    ApplicationDbContext db,
    UserManager<ApplicationUser> userManager) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(string? search, string? subjectId)
    {
        // Get all users who have the Tutor role.
        var tutorsInRole = await userManager.GetUsersInRoleAsync(Roles.Tutor);
        var tutorIds = tutorsInRole.Select(t => t.Id).ToList();

        // Only show verified tutors.
        var query = userManager.Users
            .AsNoTracking()
            .Include(u => u.PreferredSubjects)
                .ThenInclude(p => p.Subject)
            .Where(u => tutorIds.Contains(u.Id) && u.IsVerified);

        // Search by tutor name, username, course, or specialty.
        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim();

            query = query.Where(u =>
                u.FullName.Contains(search) ||
                (u.UserName != null && u.UserName.Contains(search)) ||
                u.Course.Contains(search) ||
                u.PreferredSubjects.Any(p =>
                    p.Subject.Name.Contains(search)));
        }

        // Filter by selected subject.
        if (!string.IsNullOrWhiteSpace(subjectId))
        {
            query = query.Where(u =>
                u.PreferredSubjects.Any(p => p.SubjectId == subjectId));
        }

        var tutors = await query
            .OrderBy(u => u.FullName)
            .Take(100)
            .ToListAsync();

        var selectedTutorIds = tutors.Select(t => t.Id).ToList();

        // Retrieve completed sessions, incomplete sessions, and ratings.
        var transactionStats = await db.TutoringTransactions
            .AsNoTracking()
            .Where(t => selectedTutorIds.Contains(t.TutorId))
            .GroupBy(t => t.TutorId)
            .Select(g => new
            {
                TutorId = g.Key,

                Completed = g.Count(t =>
                    t.Status == TransactionStatus.Completed),

                Incomplete = g.Count(t =>
                    t.Status == TransactionStatus.Incomplete),

                ReviewCount = g.Count(t =>
                    t.TutorRating != null),

                AverageRating = g
                    .Where(t => t.TutorRating != null)
                    .Average(t => (double?)t.TutorRating!.Value)
            })
            .ToDictionaryAsync(x => x.TutorId);

        var vm = new TutorDirectoryViewModel
        {
            Search = search,
            SubjectId = subjectId,

            Subjects = await db.Subjects
                .AsNoTracking()
                .Where(s => s.IsActive)
                .OrderBy(s => s.Name)
                .Select(s => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
                {
                    Text = s.Name,
                    Value = s.Id
                })
                .ToListAsync(),

            Tutors = tutors.Select(t =>
            {
                transactionStats.TryGetValue(t.Id, out var stats);

                return new TutorDirectoryItemViewModel
                {
                    Id = t.Id,
                    UserName = t.UserName ?? "",
                    FullName = t.FullName,
                    Course = t.Course,
                    YearLevel = t.YearLevel,
                    Section = t.Section,
                    AvatarKey = t.AvatarKey,
                    Bio = t.Bio,

                    Specialties = t.PreferredSubjects
                        .Select(p => p.Subject.Name)
                        .OrderBy(n => n)
                        .ToList(),

                    Completed = stats?.Completed ?? 0,
                    Incomplete = stats?.Incomplete ?? 0,
                    AverageRating = stats?.AverageRating,
                    ReviewCount = stats?.ReviewCount ?? 0
                };
            }).ToList()
        };

        return View(vm);
    }
}