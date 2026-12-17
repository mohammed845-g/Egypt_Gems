using Egypt_Gems.Data;
using Egypt_Gems.ViewModels.Admin;
using Egypt_Gems.ViewModels.Suggestions;
using Egypt_Gems.Models;
using Microsoft.EntityFrameworkCore;

namespace Egypt_Gems.Services;

public class AdminDashboardService(ApplicationDbContext db)
{
    public async Task<AdminDashboardViewModel> GetSummaryAsync()
    {
        var model = new AdminDashboardViewModel
        {
            ActivePlacesCount = await db.Places.CountAsync(p => p.IsActive),
            CategoriesCount = await db.Categories.CountAsync(),
            PendingSuggestionsCount = await db.PlaceSuggestions.CountAsync(s => s.Status == SuggestionStatus.Pending),
            RecentPlaces = await db.Places.AsNoTracking().OrderByDescending(p => p.CreatedAt).Take(5)
                .Select(p => new RecentPlaceViewModel
                {
                    PlaceId = p.PlaceId,
                    Name = p.Name,
                    Governorate = p.Governorate.Name,
                    CreatedAt = p.CreatedAt,
                    IsActive = p.IsActive
                }).ToListAsync(),
            PendingSuggestions = await db.PlaceSuggestions.AsNoTracking()
                .Where(s => s.Status == SuggestionStatus.Pending).OrderBy(s => s.CreatedAt).Take(5)
                .Select(s => new PlaceSuggestionListItemViewModel
                {
                    SuggestionId = s.SuggestionId,
                    Name = s.Name,
                    City = s.City,
                    Category = s.Category.Name,
                    Governorate = s.Governorate.Name,
                    Submitter = s.User.FullName,
                    Status = s.Status,
                    CreatedAt = s.CreatedAt
                }).ToListAsync()
        };
        return model;
    }
}
