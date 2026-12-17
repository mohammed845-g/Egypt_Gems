using Egypt_Gems.Models;
using Egypt_Gems.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Egypt_Gems.Controllers.Admin;

[Authorize(Roles = Roles.Admin)]
[Route("Admin/Reviews")]
public class AdminReviewsController(ReviewService reviews) : Controller
{
    [HttpGet("")]
    public async Task<IActionResult> Index() => View(await reviews.ListForModerationAsync());

    [HttpPost("Delete/{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        if (!await reviews.DeleteAsAdminAsync(id)) return NotFound();
        TempData["ReviewModerationMessage"] = "The review was removed.";
        return RedirectToAction(nameof(Index));
    }
}
