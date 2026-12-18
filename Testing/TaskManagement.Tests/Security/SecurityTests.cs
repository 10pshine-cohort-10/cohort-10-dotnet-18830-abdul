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
    public void PasswordHasher_HashFromOneInstance_VerifiesWithAnother()
    {
        // Hash database mein save hota hai aur baad mein naya hasher object usay verify karta hai
        var hash = new BCryptPasswordHasher().Hash("Sample-Pass-42");

        Assert.StartsWith("$2", hash);
        Assert.True(new BCryptPasswordHasher().Verify("Sample-Pass-42", hash));
    }

    [Fact]
    public void PasswordHasher_WithInvalidHash_ReturnsFalseInsteadOfCrashing()
    {
        var hasher = new BCryptPasswordHasher();

        Assert.False(hasher.Verify("anything", "not-a-bcrypt-hash"));
        Assert.False(hasher.Verify("anything", "$2a$1.$abcdefghijklmnopqrstuuabcdefghijklmnopqrstuvwxyz012")); // rounds number nahi
        Assert.False(hasher.Verify("anything", "$2a$11$short"));                                             // adhoora hash
        Assert.False(hasher.Verify("anything", ""));                                                         // khaali
    }

    [Fact]
    public void PasswordHasher_PasswordsThatDifferAfter72Bytes_AreNotAccepted()
    {
        var hasher = new BCryptPasswordHasher();
        var prefix = "Password1" + new string('a', 63); // bilkul 72 bytes
        var hash = hasher.Hash(prefix);

        // 72 bytes se lamba password hash hi nahi hota
        Assert.Throws<ArgumentException>(() => hasher.Hash(prefix + "X"));
        // Pehle 72 bytes same lekin aakhir mein alag: login fail hona chahiye
        Assert.False(hasher.Verify(prefix + "Y", hash));
        // Asli password ab bhi kaam karta hai
        Assert.True(hasher.Verify(prefix, hash));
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
