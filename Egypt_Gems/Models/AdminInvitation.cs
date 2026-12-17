using System.ComponentModel.DataAnnotations;

namespace Egypt_Gems.Models;

public class AdminInvitation
{
    public int AdminInvitationId { get; set; }

    [Required, MaxLength(64)]
    public string CodeHash { get; set; } = string.Empty;

    [Required]
    public string CreatedByAdminId { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime ExpiresAtUtc { get; set; }
    public DateTime? RedeemedAtUtc { get; set; }

    public ApplicationUser CreatedByAdmin { get; set; } = null!;
}
