using Egypt_Gems.Data;
using Egypt_Gems.Models;
using Egypt_Gems.ViewModels.Admin;
using Microsoft.EntityFrameworkCore;

namespace Egypt_Gems.Services;

public class CategoryService(ApplicationDbContext db)
{
    public Task<List<Category>> ListAsync() =>
        db.Categories.AsNoTracking().Include(c => c.Places).OrderBy(c => c.Name).ToListAsync();

    public async Task<Category?> FindAsync(int id) => await db.Categories.FindAsync(id);

    // Returns an error message, or null on success.
    public async Task<string?> SaveAsync(int? id, CategoryFormViewModel model)
    {
        var name = model.Name.Trim();
        if (await db.Categories.AnyAsync(c => c.Name == name && c.CategoryId != id))
            return "A category with this name already exists.";

        var category = id is null ? new Category() : await db.Categories.FindAsync(id.Value);
        if (category is null) return "Category not found.";

        category.Name = name;
        category.Description = model.Description;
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
