namespace Egypt_Gems.ViewModels.Admin;

public class AdminReviewViewModel
{
    public int ReviewId { get; set; }
    public int PlaceId { get; set; }
    public string PlaceName { get; set; } = string.Empty;
    public string Reviewer { get; set; } = string.Empty;
    public int Rating { get; set; }
    public string? Comment { get; set; }
    public DateTime CreatedAt { get; set; }
}
