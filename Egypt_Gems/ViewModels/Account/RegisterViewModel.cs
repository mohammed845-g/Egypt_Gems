using System.ComponentModel.DataAnnotations;

namespace Egypt_Gems.ViewModels.Account;

public class RegisterViewModel
{
    [Required, StringLength(100)]
    [Display(Name = "Full name")]
    public string FullName { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(256)]
    public string Email { get; set; } = string.Empty;

    [Required, DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Required, DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "Passwords do not match.")]
    [Display(Name = "Confirm password")]
    public string ConfirmPassword { get; set; } = string.Empty;

    [Required, RegularExpression("^(Visitor|Admin)$", ErrorMessage = "Choose Visitor or Admin.")]
    [Display(Name = "Account type")]
    public string AccountType { get; set; } = "Visitor";

    [DataType(DataType.Password)]
    [Display(Name = "Admin invitation code")]
    public string? AdminRegistrationCode { get; set; }
}
