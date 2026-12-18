using TaskManagement.Core.Common;
using TaskManagement.Core.DTOs.Auth;
using TaskManagement.Core.Entities;
using TaskManagement.Core.Enums;
using TaskManagement.Core.Exceptions;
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

        // BCrypt sirf pehle 72 bytes padhta hai -> lamba password reject (bytes gine jate hain, characters nahi)
        if (!PasswordRules.IsWithinBcryptLimit(dto.Password))
        {
            return ServiceResult<AuthResponseDto>.Invalid($"Password must not exceed {PasswordRules.MaxBytes} bytes (some characters, such as Urdu letters or emoji, use more than one byte).");
        }

        // Pehle spaces hatao, phir length check karo (" a " jaisa naam pass na ho)
        var fullName = dto.FullName.Trim();
        if (fullName.Length is < 2 or > 100)
        {
            return ServiceResult<AuthResponseDto>.Invalid("Full name must be 2 to 100 characters (leading and trailing spaces are not counted).");
        }

        var email = NormalizeEmail(dto.Email);

        if (await _users.EmailExistsAsync(email))
        {
            return ServiceResult<AuthResponseDto>.Conflict("An account with this email already exists.");
        }

        var user = new User
        {
            FullName = fullName,
            Email = email,
            PasswordHash = _passwordHasher.Hash(dto.Password),
            Role = UserRole.User, // koi khud ko Admin register nahi kar sakta
            CreatedAt = DateTime.UtcNow
        };

        try
        {
            await _users.AddAsync(user);
        }
        catch (DuplicateEmailException)
        {
            // Kisi aur ne isi waqt isi email se register kar liya (race condition) -> 409, 500 nahi
            return ServiceResult<AuthResponseDto>.Conflict("An account with this email already exists.");
        }

        return ServiceResult<AuthResponseDto>.Success(BuildResponse(user));
    }

    public async Task<ServiceResult<AuthResponseDto>> LoginAsync(LoginDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);
        ArgumentException.ThrowIfNullOrWhiteSpace(dto.Email);
        ArgumentException.ThrowIfNullOrEmpty(dto.Password);

        // 72 bytes se lamba password kabhi sahi nahi ho sakta (register par hi reject hota hai)
        if (!PasswordRules.IsWithinBcryptLimit(dto.Password))
        {
            return ServiceResult<AuthResponseDto>.Unauthorized("Invalid email or password.");
        }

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
