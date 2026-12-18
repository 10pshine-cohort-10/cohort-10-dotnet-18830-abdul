namespace TaskManagement.Core.Exceptions;

/// <summary>
/// Database ne naya user is liye reject kiya ke ye email pehle se maujood hai
/// (jaise do log bilkul ek hi waqt par same email se register karein).
/// AuthService isay 409 Conflict mein badal deta hai.
/// </summary>
public sealed class DuplicateEmailException : Exception
{
    public DuplicateEmailException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
