using Egypt_Gems.Models;

namespace Egypt_Gems.ViewModels.Suggestions;

public class PlaceSuggestionDetailsViewModel : PlaceSuggestionListItemViewModel
{
    public string Description { get; set; } = string.Empty;
    public string? Address { get; set; }
    public decimal? EntryPrice { get; set; }
    public string? LocationUrl { get; set; }
    public string? Reviewer { get; set; }
    public DateTime? ReviewedAt { get; set; }
}
