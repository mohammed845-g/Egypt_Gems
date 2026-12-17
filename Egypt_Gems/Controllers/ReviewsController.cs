using Egypt_Gems.Services;
using Egypt_Gems.ViewModels.Reviews;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Egypt_Gems.Controllers;

[Authorize]
public class ReviewsController(PublicPlaceService places, ReviewService reviews, FavoriteService favorites) : Controller
{
    [HttpPost]
    public async Task<IActionResult> Save(int placeId, int? reviewId, ReviewFormViewModel input)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is null) return Challenge();
        if (!ModelState.IsValid) return await InvalidForm(placeId, userId, input);

        var result = await reviews.SaveAsync(userId, placeId, reviewId, input);
        switch (result)
        {
            case ReviewSaveResult.Saved:
                TempData["ReviewMessage"] = reviewId is null ? "Your review was added." : "Your review was updated.";
                break;
            case ReviewSaveResult.AlreadyReviewed:
                TempData["ReviewError"] = "You have already reviewed this place. Edit your existing review instead.";
                break;
            case ReviewSaveResult.NotOwned:
                return NotFound();
            default:
                return NotFound();
        }
        return RedirectToAction("Details", "Places", new { id = placeId });
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int placeId, int reviewId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is null) return Challenge();
        if (!await reviews.DeleteAsync(userId, placeId, reviewId)) return NotFound();
        TempData["ReviewMessage"] = "Your review was deleted.";
        return RedirectToAction("Details", "Places", new { id = placeId });
    }

    private async Task<IActionResult> InvalidForm(int placeId, string userId, ReviewFormViewModel input)
    {
        var place = await places.FindActiveAsync(placeId);
        if (place is null) return NotFound();
        place.Reviews = await reviews.ListForPlaceAsync(placeId);
        place.CurrentUserReviewId = await reviews.OwnReviewIdAsync(userId, placeId);
        place.IsFavorite = await favorites.IsFavoriteAsync(userId, placeId);
        place.ReviewForm = input;
        return View("~/Views/Places/Details.cshtml", place);
    }
}
