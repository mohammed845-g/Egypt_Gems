using System.ComponentModel.DataAnnotations;

namespace Egypt_Gems.ViewModels.Suggestions;

public class SuggestionDecisionViewModel
{
    public int SuggestionId { get; set; }

    [StringLength(500)]
    [Display(Name = "Admin notes (optional)")]
    public string? AdminNotes { get; set; }
}
