using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PALearn.Data;
using PALearn.Models;
using PALearn.Models.ViewModels;

namespace PALearn.Controllers;

[Authorize(Roles = Roles.Student)]
public class BecomeTutorController(
    ApplicationDbContext db,
    UserManager<ApplicationUser> userManager,
    IWebHostEnvironment env) : Controller
{
    private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png", ".pdf"];
    private const long MaxFileBytes = 5 * 1024 * 1024; // 5 MB

    public IActionResult Index() => RedirectToAction(nameof(Apply));

    [HttpGet]
    public async Task<IActionResult> Apply()
    {
        var user = await userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        if (await userManager.IsInRoleAsync(user, Roles.Tutor))
            return RedirectToAction("Index", "Home");

        var vm = new BecomeTutorViewModel();
        await LoadStateAsync(user, vm);

        // On resubmit, pre-tick the subjects they chose last time
        vm.SelectedSubjectIds = await db.UserSubjects
            .Where(us => us.UserId == user.Id)
            .Select(us => us.SubjectId)
            .ToListAsync();

        return View(vm);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Apply(BecomeTutorViewModel vm)
    {
        var user = await userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        if (await userManager.IsInRoleAsync(user, Roles.Tutor))
            return RedirectToAction("Index", "Home");

        await LoadStateAsync(user, vm);
        if (ViewData["Blocked"] != null || ViewData["Pending"] != null)
            return View(vm);   // can't apply right now; the page explains why

        // Subjects: at least one, and all must be active subjects
        var selected = vm.SelectedSubjectIds.Distinct().ToList();
        if (selected.Count == 0)
        {
            ModelState.AddModelError(nameof(vm.SelectedSubjectIds), "Please pick at least one subject you can teach.");
        }
        else
        {
            var validCount = await db.Subjects.CountAsync(s => s.IsActive && selected.Contains(s.Id));
            if (validCount != selected.Count)
                ModelState.AddModelError(nameof(vm.SelectedSubjectIds), "One of the chosen subjects is not available.");
        }

        // Supporting file is required
        var ext = "";
        if (vm.SupportingFile == null || vm.SupportingFile.Length == 0)
        {
            if (ModelState[nameof(vm.SupportingFile)]?.Errors.Count is null or 0)
                ModelState.AddModelError(nameof(vm.SupportingFile), "Please upload a supporting file.");
        }
        else
        {
            ext = Path.GetExtension(vm.SupportingFile.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(ext))
                ModelState.AddModelError(nameof(vm.SupportingFile), "Only JPG, PNG, or PDF files are allowed.");
            else if (vm.SupportingFile.Length > MaxFileBytes)
                ModelState.AddModelError(nameof(vm.SupportingFile), "The file cannot be larger than 5 MB.");
        }

        if (!ModelState.IsValid) return View(vm);

        // Save the file outside wwwroot under a random name
        var folder = Path.Combine(env.ContentRootPath, "PrivateUploads", "verification");
        Directory.CreateDirectory(folder);
        var storedName = $"{Guid.NewGuid()}{ext}";
        await using (var stream = System.IO.File.Create(Path.Combine(folder, storedName)))
        {
            await vm.SupportingFile!.CopyToAsync(stream);
        }
        var filePath = Path.Combine("verification", storedName);

        db.VerificationRequests.Add(new VerificationRequest
        {
            ApplicantId = user.Id,
            Type = VerificationType.TutorCredential,
            FilePath = filePath
        });

        // Replace their teachable subjects (diff, so we never delete + re-add the same key)
        var existing = await db.UserSubjects.Where(us => us.UserId == user.Id).ToListAsync();
        db.UserSubjects.RemoveRange(existing.Where(us => !selected.Contains(us.SubjectId)));
        var existingIds = existing.Select(us => us.SubjectId).ToHashSet();
        db.UserSubjects.AddRange(selected
            .Where(id => !existingIds.Contains(id))
            .Select(id => new UserSubject { UserId = user.Id, SubjectId = id }));

        await db.SaveChangesAsync();

        TempData["Success"] = "Your application was submitted. An admin will review it.";
        return RedirectToAction(nameof(Apply));
    }

    // Works out what the Apply page should show
    private async Task LoadStateAsync(ApplicationUser user, BecomeTutorViewModel vm)
    {
        vm.AllSubjects = await db.Subjects
            .Where(s => s.IsActive)
            .OrderBy(s => s.Name)
            .ToListAsync();

        if (!user.IsVerified)
        {
            ViewData["Blocked"] = "Your student account must be verified before you can apply as a tutor.";
            return;
        }

        var latest = await db.VerificationRequests
            .Where(v => v.ApplicantId == user.Id && v.Type == VerificationType.TutorCredential)
            .OrderByDescending(v => v.CreatedAt)
            .FirstOrDefaultAsync();

        if (latest?.Status == VerificationStatus.Pending)
            ViewData["Pending"] = latest;
        else if (latest?.Status == VerificationStatus.Rejected)
            ViewData["Rejected"] = latest;
    }
}