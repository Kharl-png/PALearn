using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using PALearn.Data;
using PALearn.Infrastructures;
using PALearn.Models;
using PALearn.Models.ViewModels;
using System.Text;

namespace PALearn.Controllers;

public class AccountController(
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager,
    ApplicationDbContext db,
    IConfiguration config,
    IWebHostEnvironment env) : Controller
{
    private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png", ".pdf"];
    private const long MaxFileBytes = 5 * 1024 * 1024; // 5 MB

    // ---------- Register ----------

    [HttpGet]
    public IActionResult Register() => View(new RegisterViewModel());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        // Decide the account type from the email domain
        if (string.IsNullOrWhiteSpace(model.Email))
        {
            ModelState.AddModelError(nameof(model.Email), "Please enter your email.");
            return View(model);
        }
        var domain = model.Email.Split('@').Last();
        var studentDomains = config["StudentEmailDomains"];
        var adminDomain = config["AdminEmailDomain"];

        // Admin-by-domain only works in Development, dapat iba domain ng admin on prod, kung hindi, tsaka na natin problemahin
        var isAdmin = env.IsDevelopment()
            && !string.IsNullOrWhiteSpace(adminDomain)
            && domain.Equals(adminDomain, StringComparison.OrdinalIgnoreCase);
        var isStudent = domain.Equals(studentDomains, StringComparison.OrdinalIgnoreCase);

        if (!isAdmin && !isStudent)
            ModelState.AddModelError(nameof(model.Email), "Please use your PUP webmail address.");

        // Students need these extra details; admins don't
        var ext = "";
        if (isStudent)
        {
            if (string.IsNullOrWhiteSpace(model.Course))
                ModelState.AddModelError(nameof(model.Course), "Please enter your course.");
            if (model.YearLevel is null)
                ModelState.AddModelError(nameof(model.YearLevel), "Please enter your year level.");
            if (string.IsNullOrWhiteSpace(model.Section))
                ModelState.AddModelError(nameof(model.Section), "Please enter your section.");

            if (model.VerificationFile is null)
            {
                ModelState.AddModelError(nameof(model.VerificationFile), "Please upload your COR.");
            }
            else
            {
                ext = Path.GetExtension(model.VerificationFile.FileName).ToLowerInvariant();
                if (!AllowedExtensions.Contains(ext))
                    ModelState.AddModelError(nameof(model.VerificationFile), "Only JPG, PNG, or PDF files are allowed.");
                else if (model.VerificationFile.Length > MaxFileBytes)
                    ModelState.AddModelError(nameof(model.VerificationFile), "The file cannot be larger than 5 MB.");
            }
        }
        if (!Avatars.Files.ContainsKey(model.AvatarKey ?? ""))
            ModelState.AddModelError(nameof(model.AvatarKey), "Please choose an avatar.");

        if (!ModelState.IsValid) return View(model);

        var user = new ApplicationUser
        {
            UserName = model.UserName,
            FullName = model.FullName,
            Email = model.Email,
            Course = model.Course ?? string.Empty,
            YearLevel = isStudent ? model.YearLevel : null,
            Section = isStudent ? model.Section : null,
            Gender = model.Gender,
            Gpa = model.Gpa,
            Bio = model.Bio,
            AvatarKey = model.AvatarKey,
            IsVerified = isAdmin,                 // admins need no COR review
            TermsAcceptedAt = DateTime.UtcNow
        };

        var result = await userManager.CreateAsync(user, model.Password);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);
            return View(model);
        }

        await userManager.AddToRoleAsync(user, isAdmin ? Roles.Admin : Roles.Student);

        if (isStudent)
        {
            var folder = Path.Combine(env.ContentRootPath, "PrivateUploads", "verification");
            Directory.CreateDirectory(folder);
            var storedName = $"{Guid.NewGuid()}{ext}";
            await using (var stream = System.IO.File.Create(Path.Combine(folder, storedName)))
            {
                await model.VerificationFile!.CopyToAsync(stream);
            }

            db.VerificationRequests.Add(new VerificationRequest
            {
                ApplicantId = user.Id,
                Type = VerificationType.BasicCredential,
                FilePath = Path.Combine("verification", storedName)
            });
            await db.SaveChangesAsync();
        }

        var token = await userManager.GenerateEmailConfirmationTokenAsync(user);
        token = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));
        var link = Url.Action(nameof(ConfirmEmail), "Account",
            new { userId = user.Id, token }, Request.Scheme);

        // TODO: send `link` by email once an email service is set up.
        if (env.IsDevelopment()) TempData["DevConfirmLink"] = link;

        return RedirectToAction(nameof(RegisterConfirmation));
    }

    [HttpGet]
    public IActionResult RegisterConfirmation() => View();

    [HttpGet]
    public async Task<IActionResult> ConfirmEmail(string userId, string token)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user is null) return NotFound();

        var decoded = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(token));
        var result = await userManager.ConfirmEmailAsync(user, decoded);

        return Content(result.Succeeded
            ? "Email confirmed. You can now log in."
            : "The confirmation link is invalid or has expired.");
    }

    // ---------- Login / Logout ----------

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View(new LoginViewModel());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        if (!ModelState.IsValid) return View(model);

        var user = await userManager.FindByEmailAsync(model.Email);
        if (user is null)
        {
            ModelState.AddModelError(string.Empty, "Invalid email or password.");
            return View(model);
        }

        var result = await signInManager.PasswordSignInAsync(
            user, model.Password, model.RememberMe, lockoutOnFailure: true);

        if (result.Succeeded)
            return !string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)
                ? Redirect(returnUrl)
                : RedirectToAction("Index", "Home");

        if (result.IsLockedOut)
            ModelState.AddModelError(string.Empty, "This account is locked or has been banned.");
        else if (result.IsNotAllowed)
            ModelState.AddModelError(string.Empty, "Please confirm your email before logging in.");
        else
            ModelState.AddModelError(string.Empty, "Invalid email or password.");

        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult AccessDenied() => Content("You do not have permission to view this page.");
}