using Moq;
using TaskManagement.Core.Common;
using TaskManagement.Core.DTOs.Auth;
using TaskManagement.Core.Entities;
using TaskManagement.Core.Enums;
using TaskManagement.Core.Interfaces;
using TaskManagement.Core.Services;
using TaskManagement.Tests.Helpers;

namespace TaskManagement.Tests.Services;

/// <summary>Sign Up / Log In ki business logic ke tests.</summary>
public class AuthServiceTests
{
    private readonly Mock<IUserRepository> _users = new();
    private readonly Mock<IPasswordHasher> _hasher = new();
    private readonly Mock<ITokenService> _tokens = new();
    private readonly AuthService _service;

    public AuthServiceTests()
    {
        _hasher.Setup(h => h.Hash(It.IsAny<string>())).Returns("hashed-password");
        _tokens.Setup(t => t.CreateToken(It.IsAny<User>()))
            .Returns(new AuthToken("fake.jwt.token", new DateTime(2030, 1, 1, 0, 0, 0, DateTimeKind.Utc)));
        _service = new AuthService(_users.Object, _hasher.Object, _tokens.Object);
    }

    private static RegisterDto ValidRegisterDto() => new()
    {
        FullName = "  Ali Khan  ",
        Email = "  Ali@Example.COM ",
        Password = "Password1",
        ConfirmPassword = "Password1"
    };

    [Fact]
    public async Task Register_WhenEmailAlreadyExists_ReturnsConflict()
    {
        _users.Setup(u => u.EmailExistsAsync("ali@example.com")).ReturnsAsync(true);

        var result = await _service.RegisterAsync(ValidRegisterDto());

        Assert.Equal(ServiceErrorType.Conflict, result.ErrorType);
        _users.Verify(u => u.AddAsync(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public async Task Register_WithNewEmail_SavesHashedPasswordAndUserRole()
    {
        User? saved = null;
        _users.Setup(u => u.EmailExistsAsync(It.IsAny<string>())).ReturnsAsync(false);
        _users.Setup(u => u.AddAsync(It.IsAny<User>()))
            .Callback<User>(u => { u.Id = 7; saved = u; })
            .Returns(Task.CompletedTask);

        var result = await _service.RegisterAsync(ValidRegisterDto());

        Assert.True(result.IsSuccess);
        Assert.Equal("fake.jwt.token", result.Data!.Token);
        Assert.NotNull(saved);
        Assert.Equal("ali@example.com", saved!.Email);      // email chhote huroof + trim
        Assert.Equal("Ali Khan", saved.FullName);            // naam trim
        Assert.Equal("hashed-password", saved.PasswordHash); // plain password kabhi save nahi
        Assert.Equal(UserRole.User, saved.Role);             // koi khud ko Admin nahi bana sakta
    }

    [Fact]
    public async Task Login_WithUnknownEmail_ReturnsUnauthorized()
    {
        _users.Setup(u => u.GetByEmailAsync(It.IsAny<string>())).ReturnsAsync((User?)null);

        var result = await _service.LoginAsync(new LoginDto { Email = "nobody@test.com", Password = "x" });

        Assert.Equal(ServiceErrorType.Unauthorized, result.ErrorType);
        Assert.Equal("Invalid email or password.", result.ErrorMessage);
    }

    [Fact]
    public async Task Login_WithWrongPassword_ReturnsUnauthorized()
    {
        _users.Setup(u => u.GetByEmailAsync("user@test.com")).ReturnsAsync(TestData.User());
        _hasher.Setup(h => h.Verify("wrong", "hashed-password")).Returns(false);

        var result = await _service.LoginAsync(new LoginDto { Email = "user@test.com", Password = "wrong" });

        Assert.Equal(ServiceErrorType.Unauthorized, result.ErrorType);
    }

    [Fact]
    public async Task Login_WithCorrectPassword_ReturnsTokenAndUser()
    {
        _users.Setup(u => u.GetByEmailAsync("user@test.com")).ReturnsAsync(TestData.User());
        _hasher.Setup(h => h.Verify("Password1", "hashed-password")).Returns(true);

        var result = await _service.LoginAsync(new LoginDto { Email = "USER@test.com", Password = "Password1" });

        Assert.True(result.IsSuccess);
        Assert.Equal("fake.jwt.token", result.Data!.Token);
        Assert.Equal(2, result.Data.User.Id);
    }
}
