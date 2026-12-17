namespace Egypt_Gems.ViewModels.Reviews;

public class ReviewEntryViewModel
{
    public int ReviewId { get; set; }
    public string Author { get; set; } = string.Empty;
    public int Rating { get; set; }
    public string? Comment { get; set; }
    public DateTime CreatedAt { get; set; }
}
