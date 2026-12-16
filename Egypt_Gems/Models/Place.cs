namespace Egypt_Gems.Models;

public class Place
{
    public int PlaceId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public int GovernorateId { get; set; }
    public string City { get; set; } = string.Empty;
    public string? Address { get; set; }
    public decimal? EntryPrice { get; set; }
    public string? OpeningHours { get; set; }
    public string? LocationUrl { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Category Category { get; set; } = null!;
    public Governorate Governorate { get; set; } = null!;
    public ICollection<Review> Reviews { get; set; } = [];
    public ICollection<Favorite> Favorites { get; set; } = [];
}
