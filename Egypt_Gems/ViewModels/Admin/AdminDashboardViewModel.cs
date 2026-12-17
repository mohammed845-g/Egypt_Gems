using Egypt_Gems.ViewModels.Suggestions;

namespace Egypt_Gems.ViewModels.Admin;

public class AdminDashboardViewModel
{
    public int ActivePlacesCount { get; set; }
    public int CategoriesCount { get; set; }
    public int PendingSuggestionsCount { get; set; }
    public IReadOnlyList<RecentPlaceViewModel> RecentPlaces { get; set; } = [];
    public IReadOnlyList<PlaceSuggestionListItemViewModel> PendingSuggestions { get; set; } = [];
}

public class RecentPlaceViewModel
{
    public int PlaceId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Governorate { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public bool IsActive { get; set; }
}
