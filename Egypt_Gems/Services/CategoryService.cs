using Egypt_Gems.Data;
using Egypt_Gems.Models;
using Egypt_Gems.ViewModels.Admin;
using Microsoft.EntityFrameworkCore;

namespace Egypt_Gems.Services;

public class CategoryService(ApplicationDbContext db)
{
    public Task<List<CategoryListItemViewModel>> ListAsync() =>
        db.Categories.AsNoTracking().OrderBy(c => c.Name)
            .Select(c => new CategoryListItemViewModel
            {
                CategoryId = c.CategoryId,
                Name = c.Name,
                PlaceCount = c.Places.Count()
            }).ToListAsync();

    public Task<Category?> FindAsync(int id) =>
        db.Categories.AsNoTracking().FirstOrDefaultAsync(c => c.CategoryId == id);

    // Returns an error message, or null on success.
    public async Task<string?> SaveAsync(int? id, CategoryFormViewModel model)
    {
        var name = model.Name.Trim();
        if (await db.Categories.AnyAsync(c => c.Name == name && c.CategoryId != id))
            return "A category with this name already exists.";

        var category = id is null ? new Category() : await db.Categories.FindAsync(id.Value);
        if (category is null) return "Category not found.";

        category.Name = name;
        category.Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim();
        if (id is null) db.Categories.Add(category);
        await db.SaveChangesAsync();
        return null;
    }

    public async Task<string?> DeleteAsync(int id)
    {
        var category = await db.Categories.FindAsync(id);
        if (category is null) return "Category not found.";
        if (await db.Places.AnyAsync(p => p.CategoryId == id) ||
            await db.PlaceSuggestions.AnyAsync(s => s.CategoryId == id))
            return "This category is in use and cannot be deleted.";

        db.Categories.Remove(category);
        await db.SaveChangesAsync();
        return null;
    }
}
