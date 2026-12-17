using Egypt_Gems.Data;
using Egypt_Gems.Models;
using Egypt_Gems.ViewModels.Reviews;
using Egypt_Gems.ViewModels.Admin;
using Microsoft.EntityFrameworkCore;

namespace Egypt_Gems.Services;

public enum ReviewSaveResult { Saved, PlaceUnavailable, AlreadyReviewed, NotOwned }

public class ReviewService(ApplicationDbContext db)
{
    public Task<int?> OwnReviewIdAsync(string userId, int placeId) =>
        db.Reviews.AsNoTracking().Where(r => r.UserId == userId && r.PlaceId == placeId)
            .Select(r => (int?)r.ReviewId).FirstOrDefaultAsync();

    public Task<List<ReviewEntryViewModel>> ListForPlaceAsync(int placeId) =>
        db.Reviews.AsNoTracking().Where(r => r.PlaceId == placeId)
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => new ReviewEntryViewModel
            {
                ReviewId = r.ReviewId,
                Author = r.User.FullName,
                Rating = r.Rating,
                Comment = r.Comment,
                CreatedAt = r.CreatedAt
            }).ToListAsync();

    public Task<List<AdminReviewViewModel>> ListForModerationAsync() =>
        db.Reviews.AsNoTracking().OrderByDescending(r => r.CreatedAt)
            .Select(r => new AdminReviewViewModel
            {
                ReviewId = r.ReviewId,
                PlaceId = r.PlaceId,
                PlaceName = r.Place.Name,
                Reviewer = r.User.FullName,
                Rating = r.Rating,
                Comment = r.Comment,
                CreatedAt = r.CreatedAt
            }).ToListAsync();

    public async Task<bool> DeleteAsAdminAsync(int reviewId)
    {
        var review = await db.Reviews.FirstOrDefaultAsync(r => r.ReviewId == reviewId);
        if (review is null) return false;
        db.Reviews.Remove(review);
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<ReviewSaveResult> SaveAsync(string userId, int placeId, int? reviewId, ReviewFormViewModel input)
    {
        if (!await db.Places.AnyAsync(p => p.PlaceId == placeId && p.IsActive))
            return ReviewSaveResult.PlaceUnavailable;

        Review review;
        if (reviewId is null)
        {
            if (await db.Reviews.AnyAsync(r => r.UserId == userId && r.PlaceId == placeId))
                return ReviewSaveResult.AlreadyReviewed;
            review = new Review { UserId = userId, PlaceId = placeId };
            db.Reviews.Add(review);
        }
        else
        {
            var existingReview = await db.Reviews.FirstOrDefaultAsync(r =>
                r.ReviewId == reviewId && r.PlaceId == placeId && r.UserId == userId);
            if (existingReview is null) return ReviewSaveResult.NotOwned;
            review = existingReview;
            review.UpdatedAt = DateTime.UtcNow;
        }

        review.Rating = input.Rating;
        review.Comment = string.IsNullOrWhiteSpace(input.Comment) ? null : input.Comment.Trim();
        try
        {
            await db.SaveChangesAsync();
            return ReviewSaveResult.Saved;
        }
        catch (DbUpdateException) when (reviewId is null)
        {
            if (await db.Reviews.AsNoTracking().AnyAsync(r => r.UserId == userId && r.PlaceId == placeId))
                return ReviewSaveResult.AlreadyReviewed;
            throw;
        }
    }

    public async Task<bool> DeleteAsync(string userId, int placeId, int reviewId)
    {
        var review = await db.Reviews.FirstOrDefaultAsync(r => r.ReviewId == reviewId
            && r.PlaceId == placeId && r.UserId == userId);
        if (review is null) return false;
        db.Reviews.Remove(review);
        await db.SaveChangesAsync();
        return true;
    }
}
