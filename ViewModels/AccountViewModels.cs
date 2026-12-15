using System.ComponentModel.DataAnnotations;

namespace GymManagement.ViewModels;

public class EmailViewModel
{
    [Required, EmailAddress]
    public string Email { get; set; } = "";
}

public class LoginViewModel : EmailViewModel
{
    [Required, DataType(DataType.Password)]
    public string Password { get; set; } = "";

    [Display(Name = "Remember me")]
    public bool RememberMe { get; set; }
    public string? ReturnUrl { get; set; }
}

public class ResetPasswordViewModel : EmailViewModel
{
    [Required]
    public string Token { get; set; } = "";

    [Required, MinLength(6), DataType(DataType.Password), Display(Name = "New password")]
    public string NewPassword { get; set; } = "";

    [Required, Compare(nameof(NewPassword)), DataType(DataType.Password), Display(Name = "Confirm password")]
    public string ConfirmPassword { get; set; } = "";
}
