using Egypt_Gems.Data;
using Egypt_Gems.Models;
using Egypt_Gems.ViewModels.Admin;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Egypt_Gems.Services;

public class PlaceService(ApplicationDbContext db, IWebHostEnvironment env)
{
    public Task<List<Place>> ListAsync() => Query().OrderBy(p => p.Name).ToListAsync();

    public Task<Place?> FindAsync(int id) => Query().FirstOrDefaultAsync(p => p.PlaceId == id);

    public Task<List<Governorate>> GovernoratesAsync() =>
        db.Governorates.AsNoTracking().OrderBy(g => g.Name).ToListAsync();

    public async Task FillListsAsync(PlaceFormViewModel model)
    {
        model.Categories = await db.Categories.OrderBy(c => c.Name)
            .Select(c => new SelectListItem(c.Name, c.CategoryId.ToString())).ToListAsync();
        model.Governorates = await db.Governorates.OrderBy(g => g.Name)
            .Select(g => new SelectListItem(g.Name, g.GovernorateId.ToString())).ToListAsync();
        model.Images = ImagePaths().Select(p => new SelectListItem(Path.GetFileName(p), p)).ToList();
    }

    public async Task<Dictionary<string, string>> ValidateAsync(PlaceFormViewModel model)
    {
        var errors = new Dictionary<string, string>();
        if (!await db.Categories.AnyAsync(c => c.CategoryId == model.CategoryId))
            errors[nameof(model.CategoryId)] = "Choose a valid category.";
        if (!await db.Governorates.AnyAsync(g => g.GovernorateId == model.GovernorateId))
            errors[nameof(model.GovernorateId)] = "Choose a valid governorate.";
        if (!string.IsNullOrEmpty(model.ImageUrl) && !ImagePaths().Contains(model.ImageUrl))
            errors[nameof(model.ImageUrl)] = "Choose an image from the list.";
        return errors;
    }

    // Creates when id is null. Returns false if the place does not exist.
    public async Task<bool> SaveAsync(int? id, PlaceFormViewModel m)
    {
        var place = id is null ? new Place() : await db.Places.FindAsync(id.Value);
        if (place is null) return false;

        place.Name = m.Name.Trim();
        place.Description = m.Description.Trim();
        place.CategoryId = m.CategoryId!.Value;
        place.GovernorateId = m.GovernorateId!.Value;
        place.City = m.City.Trim();
        place.Address = m.Address;
        place.EntryPrice = m.EntryPrice;
        place.OpeningHours = m.OpeningHours;
        place.LocationUrl = m.LocationUrl;
        place.ImageUrl = m.ImageUrl;

        if (id is null) db.Places.Add(place);
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> SetActiveAsync(int id, bool active)
    {
        var place = await db.Places.FindAsync(id);
        if (place is null) return false;
        place.IsActive = active;
        await db.SaveChangesAsync();
        return true;
    }

    private IQueryable<Place> Query() =>
        db.Places.AsNoTracking().Include(p => p.Category).Include(p => p.Governorate);

    private List<string> ImagePaths()
    {
        var folder = Path.Combine(env.WebRootPath, "images", "places");
        if (!Directory.Exists(folder)) return [];
        return Directory.GetFiles(folder)
            .Where(f => Path.GetExtension(f).ToLowerInvariant() is ".jpg" or ".jpeg" or ".png" or ".webp")
            .Select(f => "/images/places/" + Path.GetFileName(f))
            .Order().ToList();
    }
}
