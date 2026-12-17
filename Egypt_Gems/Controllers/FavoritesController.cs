using Egypt_Gems.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Egypt_Gems.Controllers;

[Authorize]
public class FavoritesController(FavoriteService favorites) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is null) return Challenge();
        return View(await favorites.ListForUserAsync(userId));
    }

    [HttpPost]
    public async Task<IActionResult> Toggle(int placeId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is null) return Challenge();
        var result = await favorites.ToggleAsync(userId, placeId);
        if (result is null) return NotFound();
        TempData["FavoriteMessage"] = result.Value ? "Place added to your favorites." : "Place removed from your favorites.";
        return RedirectToAction("Details", "Places", new { id = placeId });
    }

    [HttpPost]
    public async Task<IActionResult> Remove(int placeId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is null) return Challenge();
        await favorites.RemoveAsync(userId, placeId);
        TempData["FavoriteMessage"] = "Place removed from your favorites.";
        return RedirectToAction(nameof(Index));
    }
}
