using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Egypt_Gems.ViewModels.Suggestions;

public class PlaceSuggestionFormViewModel : IValidatableObject
{
    [Required, StringLength(150)] public string Name { get; set; } = string.Empty;
    [Required, StringLength(2000)] public string Description { get; set; } = string.Empty;
    [Required, Display(Name = "Category")] public int? CategoryId { get; set; }
    [Required, Display(Name = "Governorate")] public int? GovernorateId { get; set; }
    [Required, StringLength(100)] public string City { get; set; } = string.Empty;
    [StringLength(300)] public string? Address { get; set; }
    [Range(0, 99999999.99), Display(Name = "Entry price (EGP)")] public decimal? EntryPrice { get; set; }
    [StringLength(500), Display(Name = "Location URL")] public string? LocationUrl { get; set; }

    [ValidateNever] public IEnumerable<SelectListItem> Categories { get; set; } = [];
    [ValidateNever] public IEnumerable<SelectListItem> Governorates { get; set; } = [];

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!string.IsNullOrWhiteSpace(LocationUrl) &&
            !(Uri.TryCreate(LocationUrl, UriKind.Absolute, out var uri) &&
              (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps)))
        {
            yield return new ValidationResult("Enter a full http or https link.", [nameof(LocationUrl)]);
        }
    }
}
