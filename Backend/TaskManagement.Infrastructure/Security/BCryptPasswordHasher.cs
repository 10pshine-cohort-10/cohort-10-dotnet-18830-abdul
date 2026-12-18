using TaskManagement.Core.Common;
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

    public string Hash(string password)
    {
        ArgumentException.ThrowIfNullOrEmpty(password);

        // 72 bytes se aage BCrypt kuch nahi padhta, is liye aisa password hash hi nahi karte
        if (!PasswordRules.IsWithinBcryptLimit(password))
        {
            throw new ArgumentException($"Password must not exceed {PasswordRules.MaxBytes} UTF-8 bytes.", nameof(password));
        }

        return BCrypt.Net.BCrypt.HashPassword(password, WorkFactor);
    }

    public bool Verify(string password, string passwordHash)
    {
        // Lamba password kabhi match nahi hona chahiye (warna pehle 72 bytes same hone par login ho jata)
        if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(passwordHash) ||
            !PasswordRules.IsWithinBcryptLimit(password))
        {
            return false;
        }

        try
        {
            return BCrypt.Net.BCrypt.Verify(password, passwordHash);
        }
        catch (Exception ex) when (ex is BCrypt.Net.SaltParseException
                                      or ArgumentException
                                      or FormatException
                                      or IndexOutOfRangeException)
        {
            // Database mein ghalat/toota hua hash ho to login fail (false), 500 error nahi.
            // FormatException: jaise "$2a$1.$..." (rounds number nahi); IndexOutOfRange: adhoora hash.
            return false;
        }
    }
}
