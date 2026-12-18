using TaskManagement.Core.Common;
using TaskManagement.Core.DTOs.Auth;

namespace TaskManagement.Core.Interfaces;

/// <summary>Sign Up aur Log In ki business logic.</summary>
public interface IAuthService
{
    Task<ServiceResult<AuthResponseDto>> RegisterAsync(RegisterDto dto);
    Task<ServiceResult<AuthResponseDto>> LoginAsync(LoginDto dto);
}
