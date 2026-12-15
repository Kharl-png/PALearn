using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PALearn.Models;
using PALearn.Services;

namespace PALearn.Controllers;

[Authorize(Roles = Roles.Admin)]
public class AdminUsersController(AdminUserService adminUserService) : Controller
{
    // LIST + SEARCH + FILTER
    public async Task<IActionResult> Index(string? search, string filter = "all")
    {
        var vm = await adminUserService.GetUsersAsync(search, filter);
        return View(vm);
    }

    // DETAILS
    public async Task<IActionResult> Details(string id, string? search, string filter = "all")
    {
        var vm = await adminUserService.GetUserDetailsAsync(id, search, filter);
        if (vm == null) return NotFound();

        return View(vm);
    }

    // BAN (now takes a reason, submitted from the details page)
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Ban(string id, string reason, string? search, string filter = "all")
    {
        var result = await adminUserService.BanUserAsync(id, reason, User);
        if (!result.UserFound) return NotFound();

        if (result.ErrorMessage != null)
            TempData["Error"] = result.ErrorMessage;
        else
            TempData["Success"] = result.SuccessMessage;

        return RedirectToAction(nameof(Details), new { id, search, filter });
    }

    // UNBAN
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Unban(string id, string? search, string filter = "all")
    {
        var result = await adminUserService.UnbanUserAsync(id);
        if (!result.UserFound) return NotFound();

        TempData["Success"] = result.SuccessMessage;
        return RedirectToAction(nameof(Details), new { id, search, filter });
    }
}