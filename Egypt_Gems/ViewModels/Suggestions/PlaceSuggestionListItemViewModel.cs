using Egypt_Gems.Models;

namespace Egypt_Gems.ViewModels.Suggestions;

public class PlaceSuggestionListItemViewModel
{
    public int SuggestionId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Governorate { get; set; } = string.Empty;
    public string? Submitter { get; set; }
    public SuggestionStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? AdminNotes { get; set; }
}
