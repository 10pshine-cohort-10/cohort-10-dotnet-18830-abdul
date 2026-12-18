using System.Text;

namespace TaskManagement.Core.Common;

/// <summary>
/// BCrypt password ke sirf pehle 72 BYTES padhta hai; aage ka hissa nazar-andaz ho jata hai.
/// Is liye 72 bytes se lamba password qubool nahi karte (characters nahi, UTF-8 bytes gine jate hain,
/// kyunki Urdu/emoji jaise characters ek se zyada byte lete hain).
/// </summary>
public static class PasswordRules
{
    public const int MinLength = 8;
    public const int MaxBytes = 72;

    public static bool IsWithinBcryptLimit(string password)
    {
        ArgumentNullException.ThrowIfNull(password);
        return Encoding.UTF8.GetByteCount(password) <= MaxBytes;
    }
}
