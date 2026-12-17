using Egypt_Gems.Models;
using Egypt_Gems.Services;
using Egypt_Gems.ViewModels.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Egypt_Gems.Controllers.Admin;

[Authorize(Roles = Roles.Admin)]
[Route("Admin")]
public class AdminCategoriesController(CategoryService categories, PlaceService places) : Controller
{
    [HttpGet("Categories")]
    public async Task<IActionResult> Index() => View(await categories.ListAsync());

    [HttpGet("Governorates")]
    public async Task<IActionResult> Governorates() => View(await places.GovernoratesAsync());

    [HttpGet("Categories/Create")]
    public IActionResult Create() => View("Form", new CategoryFormViewModel());

    [HttpPost("Categories/Create")]
    public Task<IActionResult> Create(CategoryFormViewModel model) => Save(null, model);

    [HttpGet("Categories/Edit/{id:int}")]
    public async Task<IActionResult> Edit(int id) =>
        await categories.FindAsync(id) is { } c
            ? View("Form", new CategoryFormViewModel { Name = c.Name, Description = c.Description })
            : NotFound();

    [HttpPost("Categories/Edit/{id:int}")]
    public Task<IActionResult> Edit(int id, CategoryFormViewModel model) => Save(id, model);

    [HttpPost("Categories/Delete/{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        TempData["Error"] = await categories.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }

    private async Task<IActionResult> Save(int? id, CategoryFormViewModel model)
    {
        if (ModelState.IsValid)
        {
            var error = await categories.SaveAsync(id, model);
            if (error is null) return RedirectToAction(nameof(Index));
            ModelState.AddModelError(nameof(model.Name), error);
        }

        return View("Form", model);
    }
}
