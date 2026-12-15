using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using TaskManagement.API.Security;
using TaskManagement.Core.Enums;
using TaskManagement.Infrastructure.Security;
using TaskManagement.Tests.Helpers;

namespace TaskManagement.Tests.Security;

/// <summary>Password hashing aur JWT token banane ke tests.</summary>
public class SecurityTests
{
    [Fact]
    public void PasswordHasher_HashIsNotPlainText_AndVerifiesCorrectly()
    {
        var hasher = new BCryptPasswordHasher();

        var hash = hasher.Hash("Secret123");

        Assert.NotEqual("Secret123", hash);
        Assert.True(hasher.Verify("Secret123", hash));
        Assert.False(hasher.Verify("WrongPass1", hash));
    }

    [Fact]
    public void PasswordHasher_VerifiesSeededAdminPassword()
    {
        // Database mein seed kiya gaya Admin@123 ka hash
        const string seededHash = "$2a$11$ZH5ks8Ju9ol2WCEGAU1l0uHibwFJrAxeoG2TmXWJkSU5l4JlX/Fa.";

        Assert.True(new BCryptPasswordHasher().Verify("Admin@123", seededHash));
    }

    [Fact]
    public void PasswordHasher_WithInvalidHash_ReturnsFalseInsteadOfCrashing()
    {
        Assert.False(new BCryptPasswordHasher().Verify("anything", "not-a-bcrypt-hash"));
    }

    [Fact]
    public void JwtTokenService_CreatesTokenWithUserClaims()
    {
        var settings = Options.Create(new JwtSettings
        {
            Issuer = "test-issuer",
            Audience = "test-audience",
            Key = "unit-test-secret-key-that-is-long-enough-123",
            ExpiryMinutes = 30
        });
        var service = new JwtTokenService(settings);
        var user = TestData.User(id: 42, email: "admin@test.com", role: UserRole.Admin);

        var result = service.CreateToken(user);

        var token = new JsonWebToken(result.Token);
        Assert.Equal("test-issuer", token.Issuer);
        Assert.Contains("test-audience", token.Audiences);
        Assert.Contains(token.Claims, c => c.Value == "42");
        Assert.Contains(token.Claims, c => c.Value == "Admin");
        Assert.True(result.ExpiresAt > DateTime.UtcNow.AddMinutes(25));
    }
}
