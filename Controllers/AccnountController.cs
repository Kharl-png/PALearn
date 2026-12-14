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
    IWebHostEnvironment env) : Controller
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