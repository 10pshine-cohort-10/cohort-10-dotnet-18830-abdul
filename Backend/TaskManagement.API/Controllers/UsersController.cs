using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManagement.Core.DTOs.Users;
using TaskManagement.Core.Interfaces;

namespace TaskManagement.API.Controllers;

/// <summary>User Profile (/me) aur users ki list (sirf Admin, task assign karne ke dropdown ke liye).</summary>
[Route("api/[controller]")]
[Authorize]
public class UsersController : ApiControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        ArgumentNullException.ThrowIfNull(userService);
        _userService = userService;
    }

    /// <summary>Login wale user ki profile. GET /api/users/me</summary>
    [HttpGet("me")]
    [ProducesResponseType<UserDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserDto>> GetMe()
    {
        var result = await _userService.GetByIdAsync(CurrentUser.UserId);
        return result.IsSuccess ? Ok(result.Data) : ToErrorResponse(result);
    }

    /// <summary>Saare users. Sirf Admin. GET /api/users</summary>
    [HttpGet]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType<List<UserDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<List<UserDto>>> GetAll()
    {
        var users = await _userService.GetAllAsync();
        return Ok(users);
    }
}
