using Egypt_Gems.Models;
using Microsoft.EntityFrameworkCore;

namespace Egypt_Gems.Data.Seed;

// Development only: adds sample places when the table is empty.
public static class DemoDataSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        if (await db.Places.AnyAsync()) return;

        (string Name, int Category, int Governorate, string City, string Image, string Text)[] demo =
        [
            ("White Desert", 2, 13, "Farafra", "white-desert", "White chalk rock formations shaped by wind."),
            ("Dendera Temple", 1, 25, "Qena", "dendera", "An ancient temple complex dedicated to Hathor."),
            ("Al-Azhar Mosque", 3, 1, "Cairo", "al-azhar", "A historic mosque in the heart of Islamic Cairo."),
            ("Tunis Village", 4, 7, "Youssef El Seddik", "tunis-village", "A village known for pottery, overlooking Lake Qarun.")
        ];

        // Look up categories that still exist, so deleted ones are skipped.
        var categoryIds = await db.Categories.Select(c => c.CategoryId).ToListAsync();
        db.Places.AddRange(demo.Where(d => categoryIds.Contains(d.Category)).Select(d => new Place
        {
            Name = d.Name, CategoryId = d.Category, GovernorateId = d.Governorate,
            City = d.City, Description = d.Text, ImageUrl = $"/images/places/{d.Image}.jpg"
        }));
        await db.SaveChangesAsync();
    }
}
