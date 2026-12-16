using Egypt_Gems.Models;

namespace Egypt_Gems.Data.Seed;

// IDs are fixed so that migrations stay stable.
public static class ReferenceData
{
    public static readonly Category[] Categories =
    [
        new() { CategoryId = 1, Name = "Historical" },
        new() { CategoryId = 2, Name = "Natural" },
        new() { CategoryId = 3, Name = "Religious" },
        new() { CategoryId = 4, Name = "Entertainment" },
    ];

    public static readonly Governorate[] Governorates =
    [
        new() { GovernorateId = 1, Name = "Cairo" },
        new() { GovernorateId = 2, Name = "Giza" },
        new() { GovernorateId = 3, Name = "Alexandria" },
        new() { GovernorateId = 4, Name = "Dakahlia" },
        new() { GovernorateId = 5, Name = "Red Sea" },
        new() { GovernorateId = 6, Name = "Beheira" },
        new() { GovernorateId = 7, Name = "Fayoum" },
        new() { GovernorateId = 8, Name = "Gharbia" },
        new() { GovernorateId = 9, Name = "Ismailia" },
        new() { GovernorateId = 10, Name = "Monufia" },
        new() { GovernorateId = 11, Name = "Minya" },
        new() { GovernorateId = 12, Name = "Qalyubia" },
        new() { GovernorateId = 13, Name = "New Valley" },
        new() { GovernorateId = 14, Name = "Suez" },
        new() { GovernorateId = 15, Name = "Aswan" },
        new() { GovernorateId = 16, Name = "Assiut" },
        new() { GovernorateId = 17, Name = "Beni Suef" },
        new() { GovernorateId = 18, Name = "Port Said" },
        new() { GovernorateId = 19, Name = "Damietta" },
        new() { GovernorateId = 20, Name = "Sharqia" },
        new() { GovernorateId = 21, Name = "South Sinai" },
        new() { GovernorateId = 22, Name = "Kafr El Sheikh" },
        new() { GovernorateId = 23, Name = "Matrouh" },
        new() { GovernorateId = 24, Name = "Luxor" },
        new() { GovernorateId = 25, Name = "Qena" },
        new() { GovernorateId = 26, Name = "North Sinai" },
        new() { GovernorateId = 27, Name = "Sohag" },
    ];
}
