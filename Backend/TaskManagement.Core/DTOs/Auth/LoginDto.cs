using System.ComponentModel.DataAnnotations;

namespace TaskManagement.Core.DTOs.Auth;

/// <summary>Log In form ka data.</summary>
public class LoginDto
{
    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Email format is not valid.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required.")]
    public string Password { get; set; } = string.Empty;
}
