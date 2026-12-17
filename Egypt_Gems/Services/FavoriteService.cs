using Egypt_Gems.Data;
using Egypt_Gems.Models;
using Egypt_Gems.ViewModels.Favorites;
using Microsoft.EntityFrameworkCore;

namespace Egypt_Gems.Services;

public class FavoriteService(ApplicationDbContext db)
{
    public Task<bool> IsFavoriteAsync(string userId, int placeId) =>
        db.Favorites.AsNoTracking().AnyAsync(f => f.UserId == userId && f.PlaceId == placeId);

    public async Task<bool> RemoveAsync(string userId, int placeId)
    {
        var favorite = await db.Favorites.FirstOrDefaultAsync(f => f.UserId == userId && f.PlaceId == placeId);
        if (favorite is null) return false;
        db.Favorites.Remove(favorite);
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool?> ToggleAsync(string userId, int placeId)
    {
        var placeIsActive = await db.Places.AnyAsync(p => p.PlaceId == placeId && p.IsActive);
        if (!placeIsActive) return null;

        var existing = await db.Favorites.FirstOrDefaultAsync(f => f.UserId == userId && f.PlaceId == placeId);
        if (existing is not null)
        {
            db.Favorites.Remove(existing);
            await db.SaveChangesAsync();
            return false;
        }

        db.Favorites.Add(new Favorite { UserId = userId, PlaceId = placeId });
        try
        {
            await db.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException)
        {
            // The unique user/place index also protects simultaneous requests.
            if (await db.Favorites.AsNoTracking().AnyAsync(f => f.UserId == userId && f.PlaceId == placeId))
                return true;
            throw;
        }
    }

    public Task<List<FavoritePlaceViewModel>> ListForUserAsync(string userId) =>
        db.Favorites.AsNoTracking().Where(f => f.UserId == userId && f.Place.IsActive)
            .OrderByDescending(f => f.CreatedAt)
            .Select(f => new FavoritePlaceViewModel
            {
                PlaceId = f.Place.PlaceId,
                Name = f.Place.Name,
                Category = f.Place.Category.Name,
                Governorate = f.Place.Governorate.Name,
                City = f.Place.City,
                ImageUrl = f.Place.ImageUrl,
                EntryPrice = f.Place.EntryPrice,
                AverageRating = f.Place.Reviews.Any() ? f.Place.Reviews.Average(r => (double?)r.Rating) : null,
                SavedAt = f.CreatedAt
            }).ToListAsync();
}
