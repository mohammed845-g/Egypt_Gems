using Egypt_Gems.Services;
using Egypt_Gems.ViewModels.Suggestions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Egypt_Gems.Controllers;

[Authorize]
public class SuggestionsController(PlaceSuggestionService suggestions) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new PlaceSuggestionFormViewModel();
        await suggestions.FillFormListsAsync(model);
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Create(PlaceSuggestionFormViewModel model)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is null) return Challenge();

        if (ModelState.IsValid && !await suggestions.SubmitAsync(userId, model))
            ModelState.AddModelError(string.Empty, "Choose a valid category and governorate.");
        if (!ModelState.IsValid)
        {
            await suggestions.FillFormListsAsync(model);
            return View(model);
        }

        TempData["SuggestionMessage"] = "Your place suggestion was submitted for review.";
        return RedirectToAction(nameof(Mine));
    }

    [HttpGet]
    public async Task<IActionResult> Mine()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is null) return Challenge();
        return View(await suggestions.ListForUserAsync(userId));
    }
}
