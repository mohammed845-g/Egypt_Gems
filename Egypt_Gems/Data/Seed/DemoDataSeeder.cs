using Egypt_Gems.Models;
using Microsoft.EntityFrameworkCore;

namespace Egypt_Gems.Data.Seed;

// Development only: keeps the curated sample places available without duplicating them.
public static class DemoDataSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        (string Name, int Category, int Governorate, string City, string Text, string Image, decimal? EntryPrice)[] demo =
        [
            ("White Desert", 2, 13, "Farafra", "A protected desert landscape known for its wind-shaped white chalk formations.", "/images/places/white-desert.jpg", 20m),
            ("Dendera Temple", 1, 25, "Qena", "An ancient temple complex dedicated to Hathor, with richly decorated halls and ceilings.", "/images/places/dendera-temple.jpg", 20m),
            ("Al-Azhar Mosque", 3, 1, "Cairo", "A historic mosque and center of learning in the heart of Islamic Cairo.", "/images/places/al-azhar-mosque.jpg", null),
            ("Tunis Village", 4, 7, "Youssef El Seddik", "A lakeside village known for its pottery workshops and Fayoum craft traditions.", "/images/places/tunis-village.jpg", null),
            ("Wadi Al-Hitan", 2, 7, "Youssef El Seddik", "A desert protected area famous for its fossil record of ancient whales.", "/images/places/wadi-al-hitan.jpg", 50m),
            ("Qasr Qarun Temple", 1, 7, "Qasr Qarun", "An ancient temple at the archaeological site of Dionysias in the Fayoum region.", "/images/places/qasr-qarun.jpg", 10m),
            ("Bagawat Cemetery", 1, 13, "Kharga", "An early Christian cemetery near Kharga Oasis, with mud-brick funerary chapels.", "/images/places/bagawat.jpg", 10m),
            ("Siwa Oasis", 2, 23, "Siwa", "A Western Desert oasis known for palm groves, springs, and the historic Shali settlement.", "/images/places/siwa-oasis.jpg", null),
            ("Colored Canyon", 2, 21, "Nuweiba", "A narrow sandstone canyon in South Sinai, known for its layered, mineral-colored rock walls.", "/images/places/colored-canyon.jpg", null),
            ("Nubian Villages", 4, 15, "Aswan", "Colorful Nubian settlements along the Nile near Aswan, known for decorated homes and Nubian architectural traditions.", "/images/places/nubian-villages.jpg", null),
            ("Blue Lagoon", 2, 21, "Dahab", "A remote clear-water lagoon north of Ras Abu Galum, reachable from the Dahab area by trail, camel, or 4x4.", "/images/places/blue-lagoon-dahab.jpg", null)
        ];

        // Look up reference data that still exists, so deleted entries are skipped.
        var categoryIds = await db.Categories.Select(c => c.CategoryId).ToListAsync();
        var governorateIds = await db.Governorates.Select(g => g.GovernorateId).ToListAsync();
        var names = demo.Select(place => place.Name).ToArray();
        var existingPlaces = await db.Places
            .Where(place => names.Contains(place.Name))
            .ToListAsync();
        var existingNames = existingPlaces.Select(place => place.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);

        // Give prior demo rows their bundled image, but preserve any image set by an admin.
        foreach (var place in existingPlaces.Where(place => string.IsNullOrWhiteSpace(place.ImageUrl)))
        {
            place.ImageUrl = demo.First(sample => sample.Name.Equals(place.Name, StringComparison.OrdinalIgnoreCase)).Image;
        }

        // Backfill documented sample prices without overwriting values maintained by an admin.
        foreach (var place in existingPlaces.Where(place => place.EntryPrice is null))
        {
            place.EntryPrice = demo.First(sample => sample.Name.Equals(place.Name, StringComparison.OrdinalIgnoreCase)).EntryPrice;
        }

        db.Places.AddRange(demo
            .Where(place => !existingNames.Contains(place.Name)
                && categoryIds.Contains(place.Category)
                && governorateIds.Contains(place.Governorate))
            .Select(place => new Place
            {
                Name = place.Name,
                CategoryId = place.Category,
                GovernorateId = place.Governorate,
                City = place.City,
                Description = place.Text,
                ImageUrl = place.Image,
                EntryPrice = place.EntryPrice
            }));
        await db.SaveChangesAsync();
    }
}
