using System.ComponentModel.DataAnnotations;

namespace Egypt_Gems.ViewModels.Account;

public class LoginViewModel
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Remember me")]
    public bool RememberMe { get; set; }

    [Required, RegularExpression("^(Visitor|Admin)$", ErrorMessage = "Choose Visitor or Admin.")]
    [Display(Name = "Sign in as")]
    public string AccountType { get; set; } = "Visitor";
}
