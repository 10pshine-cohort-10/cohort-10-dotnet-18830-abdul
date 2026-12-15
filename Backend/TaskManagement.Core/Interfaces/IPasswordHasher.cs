namespace TaskManagement.Core.Interfaces;

/// <summary>
/// Password ko hash karna aur check karna. Asal code (BCrypt) Infrastructure mein hai.
/// Hash ek-tarfa hota hai: hash se wapas password nahi nikal sakta.
/// </summary>
public interface IPasswordHasher
{
    string Hash(string password);
    bool Verify(string password, string passwordHash);
}
