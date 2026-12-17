using System.ComponentModel.DataAnnotations;

namespace Egypt_Gems.ViewModels.Admin;

public class CategoryFormViewModel
{
    [Required, StringLength(100)] public string Name { get; set; } = "";
    [StringLength(500)] public string? Description { get; set; }
}
