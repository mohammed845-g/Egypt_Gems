using Egypt_Gems.Data;
using Egypt_Gems.ViewModels.Places;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Egypt_Gems.Services;

public class PublicPlaceService(ApplicationDbContext db)
{
    public async Task<ExplorePlacesViewModel> ExploreAsync(ExplorePlacesViewModel filters)
    {
        filters.Page = Math.Max(1, filters.Page);
        filters.PageSize = 9;
        var query = db.Places.AsNoTracking().Where(p => p.IsActive);

        if (!string.IsNullOrWhiteSpace(filters.Search))
        {
            var term = filters.Search.Trim();
            query = query.Where(p => p.Name.Contains(term) || p.Description.Contains(term)
                || p.City.Contains(term) || (p.Address != null && p.Address.Contains(term)));
            filters.Search = term;
        }
        if (filters.GovernorateId is not null) query = query.Where(p => p.GovernorateId == filters.GovernorateId);
        if (filters.CategoryId is not null) query = query.Where(p => p.CategoryId == filters.CategoryId);
        if (filters.MinPrice is not null) query = query.Where(p => p.EntryPrice != null && p.EntryPrice >= filters.MinPrice);
        if (filters.MaxPrice is not null) query = query.Where(p => p.EntryPrice != null && p.EntryPrice <= filters.MaxPrice);

        filters.TotalCount = await query.CountAsync();
        filters.Page = Math.Min(filters.Page, Math.Max(1, filters.PageCount));
        filters.Places = await query.OrderBy(p => p.Name).Skip((filters.Page - 1) * filters.PageSize).Take(filters.PageSize)
            .Select(p => new PlaceCardViewModel
            {
                PlaceId = p.PlaceId, Name = p.Name, Category = p.Category.Name,
                Governorate = p.Governorate.Name, City = p.City, ImageUrl = p.ImageUrl,
                EntryPrice = p.EntryPrice,
                AverageRating = p.Reviews.Any() ? p.Reviews.Average(r => (double?)r.Rating) : null
            }).ToListAsync();

        filters.Governorates = await db.Governorates.AsNoTracking().OrderBy(g => g.Name)
            .Select(g => new SelectListItem(g.Name, g.GovernorateId.ToString(), g.GovernorateId == filters.GovernorateId)).ToListAsync();
        filters.Categories = await db.Categories.AsNoTracking().OrderBy(c => c.Name)
            .Select(c => new SelectListItem(c.Name, c.CategoryId.ToString(), c.CategoryId == filters.CategoryId)).ToListAsync();
        return filters;
    }

    public Task<List<PlaceCardViewModel>> FeaturedAsync(int count = 4) =>
        db.Places.AsNoTracking().Where(p => p.IsActive).OrderByDescending(p => p.CreatedAt).Take(count)
            .Select(p => new PlaceCardViewModel
            {
                PlaceId = p.PlaceId, Name = p.Name, Category = p.Category.Name,
                Governorate = p.Governorate.Name, City = p.City, ImageUrl = p.ImageUrl,
                EntryPrice = p.EntryPrice,
                AverageRating = p.Reviews.Any() ? p.Reviews.Average(r => (double?)r.Rating) : null
            }).ToListAsync();

    public Task<PlaceDetailsViewModel?> FindActiveAsync(int id) =>
        db.Places.AsNoTracking().Where(p => p.IsActive && p.PlaceId == id).Select(p => new PlaceDetailsViewModel
        {
            PlaceId = p.PlaceId, Name = p.Name, Category = p.Category.Name,
            Governorate = p.Governorate.Name, City = p.City, Description = p.Description,
            Address = p.Address, EntryPrice = p.EntryPrice, OpeningHours = p.OpeningHours,
            LocationUrl = p.LocationUrl, ImageUrl = p.ImageUrl,
            AverageRating = p.Reviews.Any() ? p.Reviews.Average(r => (double?)r.Rating) : null
        }).FirstOrDefaultAsync();
}
