using Microsoft.AspNetCore.Mvc.Rendering;

namespace Egypt_Gems.ViewModels.Places;

public class ExplorePlacesViewModel
{
    public string? Search { get; set; }
    public int? GovernorateId { get; set; }
    public int? CategoryId { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 9;
    public int TotalCount { get; set; }
    public IReadOnlyList<PlaceCardViewModel> Places { get; set; } = [];
    public IEnumerable<SelectListItem> Governorates { get; set; } = [];
    public IEnumerable<SelectListItem> Categories { get; set; } = [];
    public int PageCount => (int)Math.Ceiling(TotalCount / (double)PageSize);
}
