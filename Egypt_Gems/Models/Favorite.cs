namespace Egypt_Gems.Models;

public class Favorite
{
    public int FavoriteId { get; set; }
    public string UserId { get; set; } = string.Empty;
    public int PlaceId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ApplicationUser User { get; set; } = null!;
    public Place Place { get; set; } = null!;
}
