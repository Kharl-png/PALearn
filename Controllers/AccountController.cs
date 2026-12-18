using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using PALearn.Models;
using PALearn.Models.ViewModels;
using PALearn.Services;
using System.Text;

namespace PALearn.Controllers;

public class AccountController(
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager,
    IAccountTypeResolver accounts,
    IVerificationService verification,
    IWebHostEnvironment env,
    IConfiguration config,
    IEmailService emails,
    ILogger<AccountController> logger) : Controller
{
    // ---------- Register ----------

    [HttpGet]
    public IActionResult Register() => View(new RegisterViewModel());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var type = accounts.Resolve(model.Email);
        var isAdmin = type == AccountType.Admin;
        var isStudent = type == AccountType.Student;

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
            IsVerified = isAdmin, // admins need no COR review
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
            await verification.SubmitCredentialAsync(user.Id, model.VerificationFile!);

        await SendConfirmationAsync(user);

        return RedirectToAction(nameof(RegisterConfirmation));
    }

    [HttpGet]
    public IActionResult RegisterConfirmation() => View();

    [HttpGet]
    public async Task<IActionResult> ConfirmEmail(string? userId, string? token)
    {
        if (userId is null || token is null) return BadRequest();

        var user = await userManager.FindByIdAsync(userId);
        if (user is null) return NotFound();

        string decoded;
        try { decoded = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(token)); }
        catch (FormatException) { return BadRequest(); }

        var result = await userManager.ConfirmEmailAsync(user, decoded);
        return View(result.Succeeded);
    }

    private async Task SendConfirmationAsync(ApplicationUser user)
    {
        // Offline fallback for the demo (Development only)
        if (env.IsDevelopment() && config.GetValue<bool>("Email:SkipConfirmation"))
        {
            user.EmailConfirmed = true;
            await userManager.UpdateAsync(user);
            return;
        }

        var token = await userManager.GenerateEmailConfirmationTokenAsync(user);
        token = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));
        var link = Url.Action(nameof(ConfirmEmail), "Account",
            new { userId = user.Id, token }, Request.Scheme)!;

        if (env.IsDevelopment()) TempData["DevConfirmLink"] = link;

        try
        {
            await emails.SendAsync(user.Email!, "Confirm your PALearn account",
                $"<p>Click <a href='{System.Net.WebUtility.HtmlEncode(link)}'>here</a> to confirm your email.</p>");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Could not send confirmation email to user {UserId}", user.Id);
        }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ResendConfirmation(string email)
    {
        var user = await userManager.FindByEmailAsync(email ?? "");
        if (user != null && !user.EmailConfirmed)
            await SendConfirmationAsync(user);

        // same response either way, so nobody can check which emails are registered
        return RedirectToAction(nameof(RegisterConfirmation));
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
    public IActionResult AccessDenied() => View();
}