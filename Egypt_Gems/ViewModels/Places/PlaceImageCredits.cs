namespace Egypt_Gems.ViewModels.Places;

public sealed record PlaceImageCredit(string Photographer, string SourceUrl, string License, string LicenseUrl);

public static class PlaceImageCredits
{
    private static readonly IReadOnlyDictionary<string, PlaceImageCredit> Credits =
        new Dictionary<string, PlaceImageCredit>(StringComparer.OrdinalIgnoreCase)
        {
            ["white-desert.jpg"] = new("Myousry6666", "https://commons.wikimedia.org/wiki/File:White_Desert_Egypt.jpg", "CC BY-SA 4.0", "https://creativecommons.org/licenses/by-sa/4.0/"),
            ["dendera-temple.jpg"] = new("Ahmedsalahemam", "https://commons.wikimedia.org/wiki/File:Dendera-Qena-21.jpg", "CC BY-SA 4.0", "https://creativecommons.org/licenses/by-sa/4.0/"),
            ["al-azhar-mosque.jpg"] = new("Ashashyou", "https://commons.wikimedia.org/wiki/File:Al-Azhar_mosque.jpg", "CC BY-SA 4.0", "https://creativecommons.org/licenses/by-sa/4.0/"),
            ["tunis-village.jpg"] = new("Hatem Moushir", "https://commons.wikimedia.org/wiki/File:Tunis_village_-Fayoum_by_Hatem_Moushir_8.JPG", "CC BY-SA 3.0", "https://creativecommons.org/licenses/by-sa/3.0/"),
            ["wadi-al-hitan.jpg"] = new("Mohammed Moussa", "https://commons.wikimedia.org/wiki/File:Wadi_AlHitan.jpg", "CC BY-SA 3.0", "https://creativecommons.org/licenses/by-sa/3.0/"),
            ["bagawat.jpg"] = new("Roland Unger", "https://commons.wikimedia.org/wiki/File:BagawatLandscape.jpg", "CC BY-SA 4.0", "https://creativecommons.org/licenses/by-sa/4.0/"),
            ["qasr-qarun.jpg"] = new("Roland Unger", "https://commons.wikimedia.org/wiki/File:QasrQarunFacade.jpg", "CC BY-SA 3.0", "https://creativecommons.org/licenses/by-sa/3.0/"),
            ["siwa-oasis.jpg"] = new("Vyacheslav Argenberg", "https://commons.wikimedia.org/wiki/File:Siwa_Oasis,_Western_Desert,_Egypt.jpg", "CC BY 4.0", "https://creativecommons.org/licenses/by/4.0/"),
            ["colored-canyon.jpg"] = new("Ahmed Emad Hamdy", "https://commons.wikimedia.org/wiki/File:Coloured_canyon.jpg", "CC BY-SA 4.0", "https://creativecommons.org/licenses/by-sa/4.0/"),
            ["nubian-villages.jpg"] = new("Warren LeMay", "https://commons.wikimedia.org/wiki/File:Corniche,_Nagaa_Suhayl_Gharb,_AG,_EGY_(48026628196).jpg", "CC0 1.0", "https://creativecommons.org/publicdomain/zero/1.0/"),
            ["blue-lagoon-dahab.jpg"] = new("Mohammed Moussa", "https://commons.wikimedia.org/wiki/File:The_Blue_Lagoon_,_Egypt.jpg", "CC BY-SA 4.0", "https://creativecommons.org/licenses/by-sa/4.0/"),
            ["coral-reef-sharm.jpg"] = new("Hannes Grobe/AWI", "https://commons.wikimedia.org/wiki/File:Red_sea-reef_3764.jpg", "CC BY 3.0", "https://creativecommons.org/licenses/by/3.0/")
        };

    public static PlaceImageCredit? Find(string? imageUrl)
    {
        if (string.IsNullOrWhiteSpace(imageUrl)) return null;
        return Credits.TryGetValue(Path.GetFileName(imageUrl), out var credit) ? credit : null;
    }
}
