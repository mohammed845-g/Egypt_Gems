using Egypt_Gems.Models;
using Egypt_Gems.Services;
using Egypt_Gems.ViewModels.Suggestions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Egypt_Gems.Controllers.Admin;

[Authorize(Roles = Roles.Admin)]
[Route("Admin/Suggestions")]
public class AdminSuggestionsController(PlaceSuggestionService suggestions) : Controller
{
    [HttpGet("")]
    public async Task<IActionResult> Index() => View(await suggestions.ListAllAsync());

    [HttpGet("Details/{id:int}")]
    public async Task<IActionResult> Details(int id) =>
        await suggestions.FindAsync(id) is { } item ? View(item) : NotFound();

    [HttpPost("Approve/{id:int}")]
    public Task<IActionResult> Approve(int id, SuggestionDecisionViewModel model) => Decide(id, model, approve: true);

    [HttpPost("Reject/{id:int}")]
    public Task<IActionResult> Reject(int id, SuggestionDecisionViewModel model) => Decide(id, model, approve: false);

    private async Task<IActionResult> Decide(int id, SuggestionDecisionViewModel model, bool approve)
    {
        if (id != model.SuggestionId || !ModelState.IsValid) return BadRequest();
        var adminId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (adminId is null) return Challenge();

        var result = approve
            ? await suggestions.ApproveAsync(id, adminId, model.AdminNotes)
            : await suggestions.RejectAsync(id, adminId, model.AdminNotes);
        if (result == SuggestionDecisionResult.NotFound) return NotFound();
        TempData[result == SuggestionDecisionResult.Processed ? "SuggestionMessage" : "SuggestionError"] =
            result == SuggestionDecisionResult.Processed
                ? (approve ? "Suggestion approved and the place is now published." : "Suggestion rejected.")
                : "This suggestion has already been reviewed.";
        return RedirectToAction(nameof(Details), new { id });
    }
}
