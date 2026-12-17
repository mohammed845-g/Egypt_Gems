namespace Egypt_Gems.ViewModels.Places;

public class PlaceCardViewModel
{
    public int PlaceId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Governorate { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public decimal? EntryPrice { get; set; }
    public double? AverageRating { get; set; }
}
