using TaskManagement.Core.DTOs.Users;

namespace TaskManagement.Core.DTOs.Auth;

/// <summary>
/// Login/Register ka jawab. React app token ko save karke har request ke saath
/// "Authorization: Bearer {token}" header mein bhejegi.
/// </summary>
public class AuthResponseDto
{
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public UserDto User { get; set; } = new();
}
