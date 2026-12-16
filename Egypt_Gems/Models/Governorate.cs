namespace Egypt_Gems.Models;

public class Governorate
{
    public int GovernorateId { get; set; }
    public string Name { get; set; } = string.Empty;

    public ICollection<Place> Places { get; set; } = [];
}
