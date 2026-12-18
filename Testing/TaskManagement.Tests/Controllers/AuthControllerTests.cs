using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using TaskManagement.API.Controllers;
using TaskManagement.Core.Common;
using TaskManagement.Core.DTOs.Auth;
using TaskManagement.Core.DTOs.Users;
using TaskManagement.Core.Interfaces;

namespace TaskManagement.Tests.Controllers;

public class AuthControllerTests
{
    private readonly Mock<IAuthService> _service = new();
    private readonly AuthController _controller;

    public AuthControllerTests()
    {
        _controller = new AuthController(_service.Object, NullLogger<AuthController>.Instance)
        {
            ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() }
        };
    }

    private static AuthResponseDto SampleResponse() => new()
    {
        Token = "jwt",
        ExpiresAt = DateTime.UtcNow.AddHours(1),
        User = new UserDto { Id = 9, Email = "new@test.com", FullName = "New User" }
    };

    [Fact]
    public async Task Login_WithValidCredentials_ReturnsOkWithToken()
    {
        _service.Setup(s => s.LoginAsync(It.IsAny<LoginDto>()))
            .ReturnsAsync(ServiceResult<AuthResponseDto>.Success(SampleResponse()));

        var response = await _controller.Login(new LoginDto { Email = "a@b.com", Password = "x" });

        var ok = Assert.IsType<OkObjectResult>(response.Result);
        Assert.Equal("jwt", ((AuthResponseDto)ok.Value!).Token);
    }

    [Fact]
    public async Task Login_WithInvalidCredentials_Returns401()
    {
        _service.Setup(s => s.LoginAsync(It.IsAny<LoginDto>()))
            .ReturnsAsync(ServiceResult<AuthResponseDto>.Unauthorized("Invalid email or password."));

        var response = await _controller.Login(new LoginDto { Email = "a@b.com", Password = "bad" });

        var result = Assert.IsType<ObjectResult>(response.Result);
        Assert.Equal(StatusCodes.Status401Unauthorized, result.StatusCode);
    }

    [Fact]
    public async Task Register_WithNewEmail_Returns201()
    {
        _service.Setup(s => s.RegisterAsync(It.IsAny<RegisterDto>()))
            .ReturnsAsync(ServiceResult<AuthResponseDto>.Success(SampleResponse()));

        var response = await _controller.Register(new RegisterDto());

        var created = Assert.IsType<CreatedResult>(response.Result);
        Assert.Equal("/api/users/me", created.Location);
    }

    [Fact]
    public async Task Register_WithExistingEmail_Returns409()
    {
        _service.Setup(s => s.RegisterAsync(It.IsAny<RegisterDto>()))
            .ReturnsAsync(ServiceResult<AuthResponseDto>.Conflict("An account with this email already exists."));

        var response = await _controller.Register(new RegisterDto());

        var result = Assert.IsType<ObjectResult>(response.Result);
        Assert.Equal(StatusCodes.Status409Conflict, result.StatusCode);
    }
}
