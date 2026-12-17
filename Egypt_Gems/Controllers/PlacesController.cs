using Egypt_Gems.ViewModels.Places;
using Egypt_Gems.Services;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Egypt_Gems.Controllers;

public class PlacesController(PublicPlaceService places, FavoriteService favorites, ReviewService reviews) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] ExplorePlacesViewModel filters)
    {
        if (filters.MinPrice < 0 || filters.MaxPrice < 0
            || (filters.MinPrice is not null && filters.MaxPrice is not null && filters.MinPrice > filters.MaxPrice))
        {
            ModelState.AddModelError(string.Empty, "Enter a valid nonnegative price range.");
            filters.MinPrice = null;
            filters.MaxPrice = null;
        }

        return View(await places.ExploreAsync(filters));
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var place = await places.FindActiveAsync(id);
        if (place is null) return NotFound();
        place.Reviews = await reviews.ListForPlaceAsync(id);
        if (User.Identity?.IsAuthenticated == true && User.FindFirstValue(ClaimTypes.NameIdentifier) is { } userId)
        {
            place.IsFavorite = await favorites.IsFavoriteAsync(userId, id);
            place.CurrentUserReviewId = await reviews.OwnReviewIdAsync(userId, id);
            var ownReview = place.Reviews.FirstOrDefault(r => r.ReviewId == place.CurrentUserReviewId);
            place.ReviewForm.Rating = ownReview?.Rating ?? 0;
            place.ReviewForm.Comment = ownReview?.Comment;
        }
        return View(place);
    }
}
