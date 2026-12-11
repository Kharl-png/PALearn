using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PALearn.Data;
using PALearn.Models;

namespace PALearn.Controllers;

[Authorize(Roles = Roles.Admin)]
public class AdminSubjectsController(ApplicationDbContext context) : Controller
{
    // LIST (with optional search)
    public async Task<IActionResult> Index(string? search)
    {
        var query = context.Subjects.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(s => s.Id.Contains(search)
                                  || s.Name.Contains(search)
                                  || s.Category.Contains(search));
        }

        ViewData["Search"] = search;
        var subjects = await query.OrderBy(s => s.Category).ThenBy(s => s.Name).ToListAsync();
        return View(subjects);
    }

    // ADD
    public IActionResult Create() => View();

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Name,Category")] Subject subject)
    {
        subject.Id = (subject.Id ?? "").Trim().ToUpperInvariant();

        if (await context.Subjects.AnyAsync(s => s.Id == subject.Id))
            ModelState.AddModelError(nameof(Subject.Id), "A subject with this code already exists.");

        if (!ModelState.IsValid)
            return View(subject);

        context.Subjects.Add(subject);   // IsActive defaults to true
        await context.SaveChangesAsync();

        TempData["Success"] = $"Subject {subject.Id} was added.";
        return RedirectToAction(nameof(Index));
    }

    // EDIT
    public async Task<IActionResult> Edit(string? id)
    {
        if (id == null) return NotFound();

        var subject = await context.Subjects.FindAsync(id);
        if (subject == null) return NotFound();

        return View(subject);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string id, [Bind("Id,Name,Category")] Subject subject)
    {
        if (id != subject.Id) return NotFound();

        if (!ModelState.IsValid)
            return View(subject);

        var existing = await context.Subjects.FindAsync(id);
        if (existing == null) return NotFound();

        existing.Name = subject.Name;
        existing.Category = subject.Category;
        await context.SaveChangesAsync();

        TempData["Success"] = $"Subject {id} was updated.";
        return RedirectToAction(nameof(Index));
    }

    // HIDE / SHOW (flips IsActive, never deletes)
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActive(string id)
    {
        var subject = await context.Subjects.FindAsync(id);
        if (subject == null) return NotFound();

        subject.IsActive = !subject.IsActive;
        await context.SaveChangesAsync();

        TempData["Success"] = $"Subject {id} is now {(subject.IsActive ? "active" : "hidden")}.";
        return RedirectToAction(nameof(Index));
    }
}