using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManagement.Core.DTOs.Auth;
using TaskManagement.Core.Interfaces;

namespace TaskManagement.API.Controllers;

/// <summary>
/// Sign Up aur Log In. [AllowAnonymous] = in endpoints ke liye token nahi chahiye.
/// </summary>
[Route("api/[controller]")]
[AllowAnonymous]
public class AuthController : ApiControllerBase
{
    private readonly IAuthService _authService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IAuthService authService, ILogger<AuthController> logger)
    {
        ArgumentNullException.ThrowIfNull(authService);
        ArgumentNullException.ThrowIfNull(logger);
        _authService = authService;
        _logger = logger;
    }

    /// <summary>Naya account banana. POST /api/auth/register</summary>
    [HttpPost("register")]
    [ProducesResponseType<AuthResponseDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AuthResponseDto>> Register([FromBody] RegisterDto dto)
    {
        var result = await _authService.RegisterAsync(dto);
        if (!result.IsSuccess)
        {
            _logger.LogWarning("Registration failed for {Email}: {Reason}", dto.Email, result.ErrorMessage);
            return ToErrorResponse(result);
        }

        _logger.LogInformation("New user registered. UserId: {UserId}, Email: {Email}",
            result.Data!.User.Id, result.Data.User.Email);

        // Location: naye user ki profile ka maujood endpoint (naye token ke saath kaam karta hai)
        return Created("/api/users/me", result.Data);
    }

    /// <summary>Login karke JWT token lena. POST /api/auth/login</summary>
    [HttpPost("login")]
    [ProducesResponseType<AuthResponseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AuthResponseDto>> Login([FromBody] LoginDto dto)
    {
        var result = await _authService.LoginAsync(dto);
        if (!result.IsSuccess)
        {
            _logger.LogWarning("Failed login attempt for {Email}", dto.Email);
            return ToErrorResponse(result);
        }

        _logger.LogInformation("User logged in. UserId: {UserId}, Role: {Role}",
            result.Data!.User.Id, result.Data.User.Role);

        return Ok(result.Data);
    }
}
