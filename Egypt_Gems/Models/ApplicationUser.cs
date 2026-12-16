using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace Egypt_Gems.Models;

public class ApplicationUser : IdentityUser
{
    [Required]
    [MaxLength(100)]
    public string FullName { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}