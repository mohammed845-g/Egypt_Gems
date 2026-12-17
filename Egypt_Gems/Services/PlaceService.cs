using Egypt_Gems.Data;
using Egypt_Gems.Models;
using Egypt_Gems.ViewModels.Admin;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Egypt_Gems.Services;

public class PlaceService(ApplicationDbContext db, IWebHostEnvironment env)
{
    private const long MaxImageSize = 8 * 1024 * 1024;

    public Task<List<Place>> ListAsync() => Query().OrderBy(p => p.Name).ToListAsync();

    public Task<Place?> FindAsync(int id) => Query().FirstOrDefaultAsync(p => p.PlaceId == id);

    public Task<List<Governorate>> GovernoratesAsync() =>
        db.Governorates.AsNoTracking().OrderBy(g => g.Name).ToListAsync();

    public async Task FillListsAsync(PlaceFormViewModel model)
    {
        model.Categories = await db.Categories.AsNoTracking().OrderBy(c => c.Name)
            .Select(c => new SelectListItem(c.Name, c.CategoryId.ToString())).ToListAsync();
        model.Governorates = await db.Governorates.AsNoTracking().OrderBy(g => g.Name)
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
        if (model.ImageFile is not null && !await IsSupportedImageAsync(model.ImageFile))
            errors[nameof(model.ImageFile)] = "Choose a JPG, PNG, or WebP image under 8 MB.";
        if (model.ImageFile is null && !string.IsNullOrEmpty(model.ImageUrl) && !ImagePaths().Contains(model.ImageUrl))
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
        place.Address = Clean(m.Address);
        place.EntryPrice = m.EntryPrice;
        place.OpeningHours = Clean(m.OpeningHours);
        place.LocationUrl = Clean(m.LocationUrl);
        string? uploadedFilePath = null;
        try
        {
            if (m.ImageFile is not null)
            {
                var extension = Path.GetExtension(m.ImageFile.FileName).ToLowerInvariant();
                var folder = Path.Combine(env.WebRootPath, "images", "places", "uploads");
                Directory.CreateDirectory(folder);
                var fileName = $"{Guid.NewGuid():N}{extension}";
                uploadedFilePath = Path.Combine(folder, fileName);
                await using (var output = new FileStream(uploadedFilePath, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                    await m.ImageFile.CopyToAsync(output);
                place.ImageUrl = $"/images/places/uploads/{fileName}";
            }
            else
            {
                place.ImageUrl = m.ImageUrl;
            }

            if (id is null) db.Places.Add(place);
            await db.SaveChangesAsync();
        }
        catch
        {
            if (uploadedFilePath is not null && File.Exists(uploadedFilePath))
                File.Delete(uploadedFilePath);
            throw;
        }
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
        return Directory.EnumerateFiles(folder, "*", SearchOption.AllDirectories)
            .Where(f => Path.GetExtension(f).ToLowerInvariant() is ".jpg" or ".jpeg" or ".png" or ".webp")
            .Select(f => "/" + Path.GetRelativePath(env.WebRootPath, f).Replace(Path.DirectorySeparatorChar, '/'))
            .Order().ToList();
    }

    private static async Task<bool> IsSupportedImageAsync(IFormFile file)
    {
        if (file.Length is <= 0 or > MaxImageSize) return false;

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        var header = new byte[12];
        await using var input = file.OpenReadStream();
        var read = 0;
        while (read < header.Length)
        {
            var count = await input.ReadAsync(header.AsMemory(read));
            if (count == 0) break;
            read += count;
        }

        return extension switch
        {
            ".jpg" or ".jpeg" => read >= 3 && header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF,
            ".png" => read >= 8 && header.AsSpan(0, 8).SequenceEqual(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A }),
            ".webp" => read >= 12 && header.AsSpan(0, 4).SequenceEqual("RIFF"u8) && header.AsSpan(8, 4).SequenceEqual("WEBP"u8),
            _ => false
        };
    }

    private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
