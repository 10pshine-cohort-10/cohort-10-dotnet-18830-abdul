using TaskManagement.Core.Common;
using TaskManagement.Core.DTOs.Auth;
using TaskManagement.Core.Entities;
using TaskManagement.Core.Enums;
using TaskManagement.Core.Interfaces;
using TaskManagement.Core.Mappings;

namespace TaskManagement.Core.Services;

/// <summary>
/// Sign Up aur Log In.
/// - Register: email pehle se ho to 409 Conflict; password BCrypt hash ho kar save hota hai; role hamesha "User".
/// - Login: email ya password ghalat ho to ek hi general message (taake hacker ko pata na chale kaunsa ghalat tha).
/// </summary>
public class AuthService : IAuthService
{
    private readonly IUserRepository _users;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;

    public AuthService(IUserRepository users, IPasswordHasher passwordHasher, ITokenService tokenService)
    {
        ArgumentNullException.ThrowIfNull(users);
        ArgumentNullException.ThrowIfNull(passwordHasher);
        ArgumentNullException.ThrowIfNull(tokenService);

        _users = users;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
    }

    public async Task<ServiceResult<AuthResponseDto>> RegisterAsync(RegisterDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);
        ArgumentException.ThrowIfNullOrWhiteSpace(dto.FullName);
        ArgumentException.ThrowIfNullOrWhiteSpace(dto.Email);
        ArgumentException.ThrowIfNullOrEmpty(dto.Password);

        var email = NormalizeEmail(dto.Email);

        if (await _users.EmailExistsAsync(email))
        {
            return ServiceResult<AuthResponseDto>.Conflict("An account with this email already exists.");
        }

        var user = new User
        {
            FullName = dto.FullName.Trim(),
            Email = email,
            PasswordHash = _passwordHasher.Hash(dto.Password),
            Role = UserRole.User, // koi khud ko Admin register nahi kar sakta
            CreatedAt = DateTime.UtcNow
        };

        await _users.AddAsync(user);

        return ServiceResult<AuthResponseDto>.Success(BuildResponse(user));
    }

    public async Task<ServiceResult<AuthResponseDto>> LoginAsync(LoginDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);
        ArgumentException.ThrowIfNullOrWhiteSpace(dto.Email);
        ArgumentException.ThrowIfNullOrEmpty(dto.Password);

        var user = await _users.GetByEmailAsync(NormalizeEmail(dto.Email));

        if (user is null || !_passwordHasher.Verify(dto.Password, user.PasswordHash))
        {
            return ServiceResult<AuthResponseDto>.Unauthorized("Invalid email or password.");
        }

        return ServiceResult<AuthResponseDto>.Success(BuildResponse(user));
    }

    private AuthResponseDto BuildResponse(User user)
    {
        var token = _tokenService.CreateToken(user);
        return new AuthResponseDto
        {
            Token = token.Token,
            ExpiresAt = token.ExpiresAt,
            User = user.ToDto()
        };
    }

    private static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();
}
