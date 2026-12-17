using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Egypt_Gems.ViewModels.Admin;

public class PlaceFormViewModel : IValidatableObject
{
    [Required, StringLength(150)] public string Name { get; set; } = "";
    [Required, StringLength(2000)] public string Description { get; set; } = "";
    [Required, Display(Name = "Category")] public int? CategoryId { get; set; }
    [Required, Display(Name = "Governorate")] public int? GovernorateId { get; set; }
    [Required, StringLength(100)] public string City { get; set; } = "";
    [StringLength(300)] public string? Address { get; set; }
    [Range(0, 99999999.99), Display(Name = "Egyptian adult entry price (EGP)")] public decimal? EntryPrice { get; set; }
    [StringLength(200), Display(Name = "Opening hours")] public string? OpeningHours { get; set; }
    [StringLength(500), Display(Name = "Location URL")] public string? LocationUrl { get; set; }
    [StringLength(500), Display(Name = "Image")] public string? ImageUrl { get; set; }
    [Display(Name = "Upload an image from your device")] public IFormFile? ImageFile { get; set; }

    [ValidateNever] public List<SelectListItem> Categories { get; set; } = [];
    [ValidateNever] public List<SelectListItem> Governorates { get; set; } = [];
    [ValidateNever] public List<SelectListItem> Images { get; set; } = [];

    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (!string.IsNullOrWhiteSpace(LocationUrl) &&
            !(Uri.TryCreate(LocationUrl, UriKind.Absolute, out var uri) &&
              (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps)))
        {
            yield return new ValidationResult("Enter a full http or https link.", [nameof(LocationUrl)]);
        }
    }
}
