namespace Egypt_Gems.Models;

public class PlaceSuggestion
{
    public int SuggestionId { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public int GovernorateId { get; set; }
    public string City { get; set; } = string.Empty;
    public string? Address { get; set; }
    public decimal? EntryPrice { get; set; }
    public string? LocationUrl { get; set; }
    public string? ImageUrl { get; set; }
    public SuggestionStatus Status { get; set; } = SuggestionStatus.Pending;
    public string? AdminNotes { get; set; }
    public string? ReviewedByAdminId { get; set; }
    public DateTime? ReviewedAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ApplicationUser User { get; set; } = null!;
    public ApplicationUser? ReviewedByAdmin { get; set; }
    public Category Category { get; set; } = null!;
    public Governorate Governorate { get; set; } = null!;
}
