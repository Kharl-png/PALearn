using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PALearn.Models;
using PALearn.Models.ViewModels;
using PALearn.Services;

namespace PALearn.Controllers;

[Authorize(Roles = Roles.Student)]   // tutors keep the Student role, so they can post too
public class TutoringRequestsController(
    ITutoringRequestService requestService,
    ITutorApplicantService applicantService,
    UserManager<ApplicationUser> userManager) : Controller
{
    private string UserId => userManager.GetUserId(User)!;

    public async Task<IActionResult> Index(bool showArchived = false) =>
        View(await requestService.GetListAsync(UserId, showArchived));

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var user = await userManager.GetUserAsync(User);
        if (user == null) return Challenge();
        if (!user.IsVerified)
        {
            TempData["Error"] = "Your account must be verified before you can post a request.";
            return RedirectToAction(nameof(Index));
        }

        var form = new RequestFormViewModel();
        await requestService.LoadSubjectsAsync(form, null);
        return View(form);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(RequestFormViewModel form)
    {
        var user = await userManager.GetUserAsync(User);
        if (user == null) return Challenge();
        if (!user.IsVerified) return Forbid();

        await ValidateSubjectAsync(form, null);
        if (!ModelState.IsValid)
        {
            await requestService.LoadSubjectsAsync(form, null);
            return View(form);
        }

        await requestService.CreateAsync(form, user.Id);
        TempData["Success"] = "Your request was posted.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(long id)
    {
        var (result, form) = await requestService.GetEditFormAsync(id, UserId);
        if (!result.Succeeded) return BackToList(result);

        await requestService.LoadSubjectsAsync(form!, form!.SubjectId);
        return View(form);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(long id, RequestFormViewModel form)
    {
        var (result, current) = await requestService.GetEditFormAsync(id, UserId);
        if (!result.Succeeded) return BackToList(result);

        await ValidateSubjectAsync(form, current!.SubjectId);
        if (!ModelState.IsValid)
        {
            form.Id = id;
            await requestService.LoadSubjectsAsync(form, current.SubjectId);
            return View(form);
        }

        var update = await requestService.UpdateAsync(id, form, UserId);
        if (!update.Succeeded) return BackToList(update);

        TempData["Success"] = "Your request was updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(long id)
    {
        var result = await requestService.DeleteAsync(id, UserId);
        if (!result.Succeeded) return BackToList(result);

        TempData["Success"] = "Your request was deleted and moved to the archive.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(long id)
    {
        var details = await applicantService.GetDetailsAsync(id, UserId);
        return details == null ? NotFound() : View(details);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeclineApplicant(long requestId, long applicationId)
    {
        var result = await applicantService.DeclineAsync(requestId, applicationId, UserId);
        if (result.IsNotFound) return NotFound();

        if (result.Succeeded) TempData["Success"] = "Applicant declined.";
        else TempData["Error"] = result.Error;
        return RedirectToAction(nameof(Details), new { id = requestId });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AcceptApplicant(
        [Bind(Prefix = "AcceptForm")] AcceptApplicantViewModel form)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = ModelState.Values.SelectMany(v => v.Errors).First().ErrorMessage;
            return RedirectToAction(nameof(Details), new { id = form.RequestId });
        }

        var result = await applicantService.AcceptAsync(form, UserId);
        if (result.IsNotFound) return NotFound();
        if (!result.Succeeded)
        {
            TempData["Error"] = result.Error;
            return RedirectToAction(nameof(Details), new { id = form.RequestId });
        }

        TempData["Success"] = "Tutor accepted. A receipt was created.";
        return RedirectToAction("Details", "Transactions", new { id = result.Id });
    }

    private async Task ValidateSubjectAsync(RequestFormViewModel form, string? currentSubjectId)
    {
        if (string.IsNullOrEmpty(form.SubjectId)) return;   // [Required] already reports this

        if (!await requestService.IsSubjectAllowedAsync(form.SubjectId, currentSubjectId))
            ModelState.AddModelError(nameof(form.SubjectId), "Please choose a valid subject.");
    }

    private IActionResult BackToList(ServiceResult result)
    {
        if (result.IsNotFound) return NotFound();

        TempData["Error"] = result.Error;
        return RedirectToAction(nameof(Index));
    }
}