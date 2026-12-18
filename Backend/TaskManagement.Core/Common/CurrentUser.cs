using TaskManagement.Core.Enums;

namespace TaskManagement.Core.Common;

/// <summary>
/// Login wala user (JWT token se nikala jata hai). Services isay role-based rules ke liye use karti hain.
/// </summary>
public sealed record CurrentUser(int UserId, UserRole Role)
{
    public bool IsAdmin => Role == UserRole.Admin;
}
