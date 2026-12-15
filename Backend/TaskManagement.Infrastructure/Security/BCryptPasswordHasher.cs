using TaskManagement.Core.Interfaces;

namespace TaskManagement.Infrastructure.Security;

/// <summary>
/// BCrypt se password hash karna. BCrypt har hash mein random "salt" daalta hai,
/// is liye do users ka same password ho tab bhi unke hash alag hote hain.
/// Work factor 11 = hash banane mein thoda waqt lagta hai, jo brute-force attack ko mushkil banata hai.
/// </summary>
public class BCryptPasswordHasher : IPasswordHasher
{
    private const int WorkFactor = 11;

    public string Hash(string password) =>
        BCrypt.Net.BCrypt.HashPassword(password, WorkFactor);

    public bool Verify(string password, string passwordHash)
    {
        try
        {
            return BCrypt.Net.BCrypt.Verify(password, passwordHash);
        }
        catch (Exception ex) when (ex is BCrypt.Net.SaltParseException or ArgumentException)
        {
            // Database mein ghalat format ka hash ho to login fail, crash nahi
            return false;
        }
    }
}
