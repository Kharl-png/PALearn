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
    private const int MaxSkills = 15;
    private const int MaxSkillLength = 40;
    private const int MaxSlots = 21;

    // /Profile/Index/demo.carlo   (no id = my own profile)
    public async Task<IActionResult> Index(string? id)
    {
        var myId = userManager.GetUserId(User)!;

        var query = userManager.Users
            .Include(u => u.PreferredSubjects).ThenInclude(p => p.Subject)
            .Include(u => u.Skills)
            .Include(u => u.Availability);

        var user = string.IsNullOrWhiteSpace(id)
            ? await query.FirstOrDefaultAsync(u => u.Id == myId)
            : await query.FirstOrDefaultAsync(u => u.NormalizedUserName == userManager.NormalizeName(id));
        if (user == null) return NotFound();

        var sessions = db.TutoringTransactions
            .Where(t => t.StudentId == user.Id || t.TutorId == user.Id);

        var completed = await sessions.CountAsync(t => t.Status == TransactionStatus.Completed);
        var incomplete = await sessions.CountAsync(t => t.Status == TransactionStatus.Incomplete);

        // ratings this user received as a tutor (+ which subject was taught)
        var reviews = await db.TutoringTransactions
            .Where(t => t.TutorId == user.Id && t.TutorRating != null)
            .OrderByDescending(t => t.EndedAt)
            .Select(t => new ReviewItem
            {
                StudentName = t.Student.FullName != "" ? t.Student.FullName : t.Student.UserName!,
                AvatarKey = t.Student.AvatarKey,
                Rating = t.TutorRating!.Value,
                Comment = t.RatingComment,
                Date = t.EndedAt ?? t.CreatedAt,
                Subjects = t.Request.Subjects.Select(s => s.Subject.Name).ToList()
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
            PreferredSubjects = isTutor ? new List<string>() : subjectNames,
            Skills = isTutor ? user.Skills.Select(s => s.Name).OrderBy(n => n).ToList() : new List<string>(),
            AvailabilityLines = isTutor ? AvailabilityHelper.ToLines(user.Availability) : new List<AvailabilityLine>()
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
            LinkedInUrl = user.LinkedInUrl,
            FacebookUrl = user.FacebookUrl,
            GitHubUrl = user.GitHubUrl,
            WebsiteUrl = user.WebsiteUrl,
            Skills = user.Skills.Select(s => s.Name).OrderBy(n => n).ToList(),
            Availability = user.Availability
                .OrderBy(a => ((int)a.Day + 6) % 7).ThenBy(a => a.Start)
                .Select(a => new AvailabilitySlotInput { Day = a.Day, Start = a.Start, End = a.End })
                .ToList(),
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

        // ----- tutor-only extras: validate everything before touching the user -----
        string? linkedIn = null, facebook = null, github = null, website = null;
        var skills = new List<string>();
        var slots = new List<AvailabilitySlotInput>();

        if (isTutor)
        {
            if (!SocialLinks.TryNormalize(vm.LinkedInUrl, SocialLinks.LinkedInHosts, out linkedIn))
                ModelState.AddModelError(nameof(vm.LinkedInUrl), "Enter a valid LinkedIn link, like linkedin.com/in/yourname.");
            if (!SocialLinks.TryNormalize(vm.FacebookUrl, SocialLinks.FacebookHosts, out facebook))
                ModelState.AddModelError(nameof(vm.FacebookUrl), "Enter a valid Facebook link, like facebook.com/yourname.");
            if (!SocialLinks.TryNormalize(vm.GitHubUrl, SocialLinks.GitHubHosts, out github))
                ModelState.AddModelError(nameof(vm.GitHubUrl), "Enter a valid GitHub link, like github.com/yourname.");
            if (!SocialLinks.TryNormalize(vm.WebsiteUrl, null, out website))
                ModelState.AddModelError(nameof(vm.WebsiteUrl), "Enter a valid website link, like yoursite.com.");

            skills = CleanSkills(vm);
            slots = CleanSlots(vm);
        }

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
        else
        {
            user.LinkedInUrl = linkedIn;
            user.FacebookUrl = facebook;
            user.GitHubUrl = github;
            user.WebsiteUrl = website;

            // skills: only add/remove what changed (there is a unique index on user + name)
            var wanted = skills.ToHashSet(StringComparer.OrdinalIgnoreCase);
            var gone = user.Skills.Where(s => !wanted.Contains(s.Name)).ToList();
            db.UserSkills.RemoveRange(gone);

            var existing = user.Skills.Select(s => s.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
            foreach (var name in skills.Where(n => !existing.Contains(n)))
                user.Skills.Add(new UserSkill { UserId = user.Id, Name = name });

            // available hours: simplest and safest is replace-all
            db.TutorAvailabilities.RemoveRange(user.Availability.ToList());
            foreach (var s in slots)
                user.Availability.Add(new TutorAvailability
                {
                    UserId = user.Id,
                    Day = s.Day,
                    Start = s.Start!.Value,
                    End = s.End!.Value
                });
        }

        await db.SaveChangesAsync();

        TempData["Success"] = "Profile updated.";
        return RedirectToAction(nameof(Index));
    }

    // ---------- helpers ----------
    private List<string> CleanSkills(EditProfileViewModel vm)
    {
        var result = new List<string>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var raw in vm.Skills ?? [])
        {
            var name = string.Join(' ', (raw ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries));
            if (name.Length == 0) continue;
            if (name.Length > MaxSkillLength)
            {
                ModelState.AddModelError(nameof(vm.Skills), $"Each skill can be at most {MaxSkillLength} characters.");
                return result;
            }
            if (seen.Add(name)) result.Add(name);
        }

        if (result.Count > MaxSkills)
            ModelState.AddModelError(nameof(vm.Skills), $"You can list up to {MaxSkills} skills.");

        return result;
    }

    private List<AvailabilitySlotInput> CleanSlots(EditProfileViewModel vm)
    {
        var clean = new List<AvailabilitySlotInput>();
        // rows where both times are blank are just ignored
        var rows = (vm.Availability ?? []).Where(r => r.Start.HasValue || r.End.HasValue).ToList();

        if (rows.Count > MaxSlots)
        {
            ModelState.AddModelError(nameof(vm.Availability), $"You can add up to {MaxSlots} time slots.");
            return clean;
        }

        foreach (var r in rows)
        {
            var valid = Enum.IsDefined(r.Day)
                && r.Start is { } s && r.End is { } e
                && s >= TimeSpan.Zero && s < TimeSpan.FromDays(1)
                && e > s && e < TimeSpan.FromDays(1);
            if (!valid)
            {
                ModelState.AddModelError(nameof(vm.Availability),
                    "Each time slot needs a day, a start time and an end time, with the start before the end.");
                return clean;
            }
            clean.Add(r);
        }

        foreach (var day in clean.GroupBy(c => c.Day))
        {
            var ordered = day.OrderBy(c => c.Start).ToList();
            for (var i = 1; i < ordered.Count; i++)
            {
                if (ordered[i].Start < ordered[i - 1].End)
                {
                    ModelState.AddModelError(nameof(vm.Availability),
                        $"Your {day.Key} time slots overlap. Please merge or fix them.");
                    return clean;
                }
            }
        }

        return clean;
    }

    private Task<ApplicationUser?> LoadMeAsync()
    {
        var myId = userManager.GetUserId(User);
        return userManager.Users
            .Include(u => u.PreferredSubjects)
            .Include(u => u.Skills)
            .Include(u => u.Availability)
            .FirstOrDefaultAsync(u => u.Id == myId);
    }

    private Task<List<Subject>> ActiveSubjectsAsync() =>
        db.Subjects.Where(s => s.IsActive).OrderBy(s => s.Name).ToListAsync();
}