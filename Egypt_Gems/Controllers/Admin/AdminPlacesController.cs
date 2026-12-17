using Egypt_Gems.Models;
using Egypt_Gems.Services;
using Egypt_Gems.ViewModels.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Egypt_Gems.Controllers.Admin;

[Authorize(Roles = Roles.Admin)]
[Route("Admin/Places")]
public class AdminPlacesController(PlaceService places) : Controller
{
    [HttpGet("")]
    public async Task<IActionResult> Index() => View(await places.ListAsync());

    [HttpGet("Details/{id:int}")]
    public async Task<IActionResult> Details(int id) =>
        await places.FindAsync(id) is { } place ? View(place) : NotFound();

    [HttpGet("Create")]
    public Task<IActionResult> Create() => Form(new PlaceFormViewModel());

    [HttpPost("Create")]
    public Task<IActionResult> Create(PlaceFormViewModel model) => Save(null, model);

    [HttpGet("Edit/{id:int}")]
    public async Task<IActionResult> Edit(int id)
    {
        var p = await places.FindAsync(id);
        if (p is null) return NotFound();
        return await Form(new PlaceFormViewModel
        {
            Name = p.Name, Description = p.Description, CategoryId = p.CategoryId,
            GovernorateId = p.GovernorateId, City = p.City, Address = p.Address,
            EntryPrice = p.EntryPrice, OpeningHours = p.OpeningHours,
            LocationUrl = p.LocationUrl, ImageUrl = p.ImageUrl
        });
    }

    [HttpPost("Edit/{id:int}")]
    public Task<IActionResult> Edit(int id, PlaceFormViewModel model) => Save(id, model);

    [HttpPost("SetActive/{id:int}")]
    public async Task<IActionResult> SetActive(int id, bool active) =>
        await places.SetActiveAsync(id, active) ? RedirectToAction(nameof(Index)) : NotFound();

    private async Task<IActionResult> Save(int? id, PlaceFormViewModel model)
    {
        if (ModelState.IsValid)
        {
            foreach (var (key, message) in await places.ValidateAsync(model))
                ModelState.AddModelError(key, message);
        }

        if (!ModelState.IsValid) return await Form(model);
        return await places.SaveAsync(id, model) ? RedirectToAction(nameof(Index)) : NotFound();
    }

    private async Task<IActionResult> Form(PlaceFormViewModel model)
    {
        await places.FillListsAsync(model);
        return View("Form", model);
    }
}
