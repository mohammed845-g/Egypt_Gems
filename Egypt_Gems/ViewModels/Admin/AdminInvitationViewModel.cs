using System.ComponentModel.DataAnnotations;

namespace Egypt_Gems.ViewModels.Admin;

public class AdminInvitationViewModel
{
    [Range(1, 168)]
    [Display(Name = "Valid for (hours)")]
    public int ValidForHours { get; set; } = 24;

    public string? GeneratedCode { get; set; }
    public DateTime? ExpiresAtUtc { get; set; }
}
