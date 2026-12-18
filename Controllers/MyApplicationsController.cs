using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PALearn.Data;
using PALearn.Models;

namespace PALearn.Controllers;

[Authorize(Roles = Roles.Tutor)]
public class MyApplicationsController(
    ApplicationDbContext db,
    UserManager<ApplicationUser> userManager) : Controller
{
    public async Task<IActionResult> Index()
    {
        var userId = userManager.GetUserId(User);

        var applications = await db.TutorApplications
            .Include(a => a.Request).ThenInclude(r => r.Author)
            .Include(a => a.Request).ThenInclude(r => r.Subjects).ThenInclude(s => s.Subject)
            .Where(a => a.ApplicantId == userId)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync();

        return View(applications);
    }
}