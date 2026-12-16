namespace Egypt_Gems.Models;

public class Review
{
    public int ReviewId { get; set; }
    public string UserId { get; set; } = string.Empty;
    public int PlaceId { get; set; }
    public int Rating { get; set; }
    public string? Comment { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public ApplicationUser User { get; set; } = null!;
    public Place Place { get; set; } = null!;
}
