using System.ComponentModel.DataAnnotations;

namespace Egypt_Gems.ViewModels.Reviews;

public class ReviewFormViewModel
{
    [Range(1, 5, ErrorMessage = "Choose a rating from 1 to 5.")]
    [Display(Name = "Your rating")]
    public int Rating { get; set; }

    [StringLength(1000)]
    [Display(Name = "Your review")]
    public string? Comment { get; set; }
}
