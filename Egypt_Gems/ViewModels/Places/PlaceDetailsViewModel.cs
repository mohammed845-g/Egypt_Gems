namespace Egypt_Gems.ViewModels.Places;

using Egypt_Gems.ViewModels.Reviews;

public class PlaceDetailsViewModel : PlaceCardViewModel
{
    public string Description { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string? OpeningHours { get; set; }
    public string? LocationUrl { get; set; }
    public bool IsFavorite { get; set; }
    public int? CurrentUserReviewId { get; set; }
    public ReviewFormViewModel ReviewForm { get; set; } = new();
    public IReadOnlyList<ReviewEntryViewModel> Reviews { get; set; } = [];
}
