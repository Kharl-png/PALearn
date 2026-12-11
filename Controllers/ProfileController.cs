using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PALearn.Data;
using PALearn.Infrastructures;
using PALearn.Models;
using PALearn.Models.ViewModels;

namespace PALearn.Controllers;

[Authorize]   // any logged-in user can view any profile
public class ProfileController(
    ApplicationDbContext db,
    UserManager<ApplicationUser> userManager) : Controller
{
    // /Profile/Index/demo.carlo   (no id = my own profile)
    public async Task<IActionResult> Index(string? id)
    {
        var myId = userManager.GetUserId(User)!;

        var query = userManager.Users
            .Include(u => u.PreferredSubjects).ThenInclude(p => p.Subject);

        var user = string.IsNullOrWhiteSpace(id)
            ? await query.FirstOrDefaultAsync(u => u.Id == myId)
            : await query.FirstOrDefaultAsync(u => u.NormalizedUserName == userManager.NormalizeName(id));
        if (user == null) return NotFound();

        var sessions = db.TutoringTransactions
            .Where(t => t.StudentId == user.Id || t.TutorId == user.Id);

        var completed = await sessions.CountAsync(t => t.Status == TransactionStatus.Completed);
        var incomplete = await sessions.CountAsync(t => t.Status == TransactionStatus.Incomplete);

        // ratings this user received as a tutor
        var reviews = await db.TutoringTransactions
            .Where(t => t.TutorId == user.Id && t.TutorRating != null)
            .OrderByDescending(t => t.EndedAt)
            .Select(t => new ReviewItem
            {
                StudentName = t.Student.FullName != "" ? t.Student.FullName : t.Student.UserName!,
                AvatarKey = t.Student.AvatarKey,
                Rating = t.TutorRating!.Value,
                Comment = t.RatingComment,
                Date = t.EndedAt ?? t.CreatedAt
            })
            .ToListAsync();

        var subjectNames = user.PreferredSubjects
            .Select(p => p.Subject.Name).OrderBy(n => n).ToList();
        var isTutor = await userManager.IsInRoleAsync(user, Roles.Tutor);

        var vm = new ProfileViewModel
        {
            User = user,
            IsOwner = user.Id == myId,
            IsTutor = isTutor,
            Completed = completed,
            Incomplete = incomplete,
            ReviewCount = reviews.Count,
            AverageRating = reviews.Count > 0 ? reviews.Average(r => (double)r.Rating) : null,
            Reviews = reviews.Take(10).ToList(),
            Specialties = isTutor ? subjectNames : new List<string>(),
            PreferredSubjects = isTutor ? new List<string>() : subjectNames
        };

        return View(vm);
    }

    // Only ever edits the logged-in user. There is no id parameter on purpose.
    public async Task<IActionResult> Edit()
    {
        var user = await LoadMeAsync();
        if (user == null) return NotFound();

        var vm = new EditProfileViewModel
        {
            FullName = user.FullName,
            AvatarKey = user.AvatarKey,
            YearLevel = user.YearLevel,
            Section = user.Section,
            Gender = user.Gender,
            Bio = user.Bio == "Empty bio" ? null : user.Bio,
            Gpa = user.Gpa,
            PreferredSubjectIds = user.PreferredSubjects.Select(p => p.SubjectId).ToList(),
            AllSubjects = await ActiveSubjectsAsync()
        };
        ViewData["IsTutor"] = await userManager.IsInRoleAsync(user, Roles.Tutor);
        return View(vm);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(EditProfileViewModel vm)
    {
        var user = await LoadMeAsync();
        if (user == null) return NotFound();

        var isTutor = await userManager.IsInRoleAsync(user, Roles.Tutor);
        var subjects = await ActiveSubjectsAsync();
        var validIds = subjects.Select(s => s.Id).ToHashSet();
        var selected = vm.PreferredSubjectIds.Where(validIds.Contains).Distinct().ToHashSet();

        if (!Avatars.Files.ContainsKey(vm.AvatarKey))   
            ModelState.AddModelError(nameof(vm.AvatarKey), "Please pick one of the avatars.");

        if (!ModelState.IsValid)
        {
            vm.AllSubjects = subjects;
            ViewData["IsTutor"] = isTutor;
            return View(vm);
        }

        user.FullName = vm.FullName.Trim();
        user.AvatarKey = vm.AvatarKey;
        user.YearLevel = vm.YearLevel;
        user.Section = string.IsNullOrWhiteSpace(vm.Section) ? null : vm.Section.Trim();
        user.Gender = string.IsNullOrWhiteSpace(vm.Gender) ? null : vm.Gender;
        user.Bio = string.IsNullOrWhiteSpace(vm.Bio) ? null : vm.Bio.Trim();
        user.Gpa = vm.Gpa;

        // tutors can't change subjects here; those go through admin review
        if (!isTutor)
        {
            var toRemove = user.PreferredSubjects
            .Where(p => validIds.Contains(p.SubjectId) && !selected.Contains(p.SubjectId))
            .ToList();
            foreach (var p in toRemove) user.PreferredSubjects.Remove(p);

            var have = user.PreferredSubjects.Select(p => p.SubjectId).ToHashSet();
            foreach (var sid in selected.Where(s => !have.Contains(s)))
                user.PreferredSubjects.Add(new UserSubject { UserId = user.Id, SubjectId = sid });
        }

        await db.SaveChangesAsync();

        TempData["Success"] = "Profile updated.";
        return RedirectToAction(nameof(Index));
    }

    // ---------- helpers ----------
    private Task<ApplicationUser?> LoadMeAsync()
    {
        var myId = userManager.GetUserId(User);
        return userManager.Users
            .Include(u => u.PreferredSubjects)
            .FirstOrDefaultAsync(u => u.Id == myId);
    }

    private Task<List<Subject>> ActiveSubjectsAsync() =>
        db.Subjects.Where(s => s.IsActive).OrderBy(s => s.Name).ToListAsync();
}